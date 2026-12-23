namespace GestaoOscAPI.Swagger
{
    /// <summary>
    /// Exemplo de resposta de um endpoint no Swagger. Pode repetir o mesmo status
    /// com nomes diferentes: a tela mostra uma lista para escolher.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class ExemploRespostaAttribute : Attribute
    {
        public int Status { get; }
        public string Nome { get; }
        public string Json { get; }

        public ExemploRespostaAttribute(int status, string nome, string json)
        {
            Status = status;
            Nome = nome;
            Json = json;
        }
    }

    /// <summary>Exemplo do corpo que o endpoint recebe.</summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class ExemploCorpoAttribute : Attribute
    {
        public string Nome { get; }
        public string Json { get; }

        public ExemploCorpoAttribute(string nome, string json)
        {
            Nome = nome;
            Json = json;
        }
    }
}
