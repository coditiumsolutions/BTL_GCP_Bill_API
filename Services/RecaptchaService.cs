using System.Text.Json;

namespace WebBilling_Lahore_ReactCore.Services
{
    public class RecaptchaService : IRecaptchaService
    {
        private readonly HttpClient _httpClient;
        private readonly string _secretKey;
        private readonly ILogger<RecaptchaService> _logger;

        public RecaptchaService(HttpClient httpClient, IConfiguration configuration, ILogger<RecaptchaService> logger)
        {
            _httpClient = httpClient;
            _secretKey = configuration["Recaptcha:SecretKey"] ?? string.Empty;
            _logger = logger;
        }

        public async Task<bool> VerifyTokenAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(_secretKey))
                return false;

            try
            {
                using var content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["secret"] = _secretKey,
                    ["response"] = token
                });

                using var response = await _httpClient.PostAsync(
                    "https://www.google.com/recaptcha/api/siteverify",
                    content);

                if (!response.IsSuccessStatusCode)
                    return false;

                await using var stream = await response.Content.ReadAsStreamAsync();
                using var document = await JsonDocument.ParseAsync(stream);

                return document.RootElement.TryGetProperty("success", out var successProp)
                       && successProp.GetBoolean();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "reCAPTCHA verification failed");
                return false;
            }
        }
    }
}
