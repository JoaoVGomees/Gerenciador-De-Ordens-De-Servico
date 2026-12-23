using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace GestaoOscAPI.Swagger
{
    /// <summary>Define a ordem e a descrição dos grupos de endpoints.</summary>
    public class TagsDocumentFilter : IDocumentFilter
    {
        public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
        {
            swaggerDoc.Tags = new List<OpenApiTag>
            {
                new OpenApiTag
                {
                    Name = ApiTags.Autenticacao,
                    Description = "Login e emissão do token JWT."
                },
                new OpenApiTag
                {
                    Name = ApiTags.Ordens,
                    Description = "Emissão, assinatura por setor, validação e cancelamento das ordens de serviço."
                },
                new OpenApiTag
                {
                    Name = ApiTags.Usuarios,
                    Description = "Consulta e cadastro de usuários. Criar, editar e excluir é restrito a administradores."
                }
            };
        }
    }
}
