using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace WebBilling_Lahore_ReactCore.Filters
{
    public class RecaptchaHeaderOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var hasRecaptcha = context.MethodInfo
                .GetCustomAttributes(true)
                .OfType<ValidateRecaptchaAttribute>()
                .Any()
                || (context.MethodInfo.DeclaringType?
                    .GetCustomAttributes(true)
                    .OfType<ValidateRecaptchaAttribute>()
                    .Any() ?? false);

            if (!hasRecaptcha)
                return;

            operation.Parameters ??= new List<OpenApiParameter>();
            operation.Parameters.Add(new OpenApiParameter
            {
                Name = ValidateRecaptchaAttribute.HeaderName,
                In = ParameterLocation.Header,
                Required = true,
                Schema = new OpenApiSchema
                {
                    Type = "string"
                }
            });
        }
    }
}
