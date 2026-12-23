using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace GestaoOscAPI.Swagger
{
    /// <summary>
    /// Mostra o cadeado só nos endpoints que realmente têm [Authorize]
    /// (o login fica sem cadeado) e documenta a resposta 401 deles.
    /// </summary>
    public class AuthorizeOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;

            bool exigeLogin = metadata.OfType<IAuthorizeData>().Any()
                           && !metadata.OfType<IAllowAnonymous>().Any();

            if (!exigeLogin)
                return;

            if (!operation.Responses.ContainsKey("401"))
            {
                operation.Responses.Add("401", new OpenApiResponse
                {
                    Description = "Token ausente, inválido ou expirado. Responde sem corpo."
                });
            }

            operation.Security = new List<OpenApiSecurityRequirement>
            {
                new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = SwaggerExtensions.EsquemaBearer
                            }
                        },
                        new List<string>()
                    }
                }
            };
        }
    }
}
