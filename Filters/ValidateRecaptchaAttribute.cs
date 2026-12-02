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

            var token = tokenValues.First()!;
            var isValid = await recaptchaService.VerifyTokenAsync(token);

            if (!isValid)
            {
                context.Result = new UnauthorizedObjectResult(new { message = "reCAPTCHA verification failed." });
                return;
            }

            await next();
        }
    }
}
