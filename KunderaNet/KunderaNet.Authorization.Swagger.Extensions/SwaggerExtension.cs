using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace KunderaNet.Authorization.Swagger.Extensions
{
    public static class SwaggerExtension
    {
        public static void AddKunderaHeaders(this SwaggerGenOptions options)
        {
            options.AddSecurityDefinition("KunderaToken",
                new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Description = "Input your token to access this API",
                });

            options.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecuritySchemeReference("KunderaToken", doc),
                    new List<string>()
                },
            });
        }
    }
}