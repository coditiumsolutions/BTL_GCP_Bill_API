using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebBilling_Lahore_ReactCore.Services;

namespace WebBilling_Lahore_ReactCore.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class ValidateRecaptchaAttribute : Attribute, IAsyncActionFilter
    {
        public const string HeaderName = "X-Recaptcha-Token";

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var recaptchaService = context.HttpContext.RequestServices.GetRequiredService<IRecaptchaService>();

            if (!context.HttpContext.Request.Headers.TryGetValue(HeaderName, out var tokenValues)
                || string.IsNullOrWhiteSpace(tokenValues.FirstOrDefault()))
            {
                context.Result = new UnauthorizedObjectResult(new { message = "reCAPTCHA token is required." });
                return;
            }

            var token = tokenValues.First()!.Trim();

            // Local Swagger testing: Development me configured secret key se bypass.
            // Production par yeh path band hai; wahan Google captcha token zaroori hai.
            var environment = context.HttpContext.RequestServices.GetRequiredService<IHostEnvironment>();
            if (environment.IsDevelopment())
            {
                var configuration = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
                var secretKey = configuration["Recaptcha:SecretKey"];
                if (SecretsMatch(token, secretKey))
                {
                    await next();
                    return;
                }
            }

            var isValid = await recaptchaService.VerifyTokenAsync(token);

            if (!isValid)
            {
                context.Result = new UnauthorizedObjectResult(new { message = "reCAPTCHA verification failed." });
                return;
            }

            await next();
        }

        private static bool SecretsMatch(string provided, string? configured)
        {
            if (string.IsNullOrWhiteSpace(provided) || string.IsNullOrWhiteSpace(configured))
                return false;

            var providedBytes = Encoding.UTF8.GetBytes(provided);
            var configuredBytes = Encoding.UTF8.GetBytes(configured);
            if (providedBytes.Length != configuredBytes.Length)
                return false;

            return CryptographicOperations.FixedTimeEquals(providedBytes, configuredBytes);
        }
    }
}
