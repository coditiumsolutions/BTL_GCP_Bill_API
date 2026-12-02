namespace WebBilling_Lahore_ReactCore.Services
{
    public interface IRecaptchaService
    {
        Task<bool> VerifyTokenAsync(string token);
    }
}
