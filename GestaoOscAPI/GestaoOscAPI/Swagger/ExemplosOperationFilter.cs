using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace GestaoOscAPI.Swagger
{
    /// <summary>Leva os [ExemploCorpo] e [ExemploResposta] dos endpoints para o Swagger.</summary>
    public class ExemplosOperationFilter : IOperationFilter
    {
        private const string Json = "application/json";

        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var corpos = context.MethodInfo.GetCustomAttributes(typeof(ExemploCorpoAttribute), false)
                .Cast<ExemploCorpoAttribute>();

            foreach (var exemplo in corpos)
            {
                if (operation.RequestBody == null)
                    break;

                foreach (var conteudo in operation.RequestBody.Content.Values)
                    conteudo.Examples[exemplo.Nome] = CriarExemplo(exemplo.Nome, exemplo.Json);
            }

            var respostas = context.MethodInfo.GetCustomAttributes(typeof(ExemploRespostaAttribute), false)
                .Cast<ExemploRespostaAttribute>();

            foreach (var exemplo in respostas)
            {
                if (!operation.Responses.TryGetValue(exemplo.Status.ToString(), out var resposta))
                    continue;

                if (!resposta.Content.TryGetValue(Json, out var conteudo))
                {
                    conteudo = new OpenApiMediaType
                    {
                        Schema = context.SchemaGenerator.GenerateSchema(typeof(ProblemDetails), context.SchemaRepository)
                    };
                    resposta.Content[Json] = conteudo;
                }

                conteudo.Examples[exemplo.Nome] = CriarExemplo(exemplo.Nome, exemplo.Json);
            }
        }

        private static OpenApiExample CriarExemplo(string nome, string json)
        {
            return new OpenApiExample
            {
                Summary = nome,
                Value = OpenApiAnyFactory.CreateFromJson(json)
            };
        }
    }
}
