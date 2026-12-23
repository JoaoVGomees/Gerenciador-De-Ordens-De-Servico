using Microsoft.Extensions.Caching.Memory;

namespace GestaoOscAPI.Services
{
    /// <summary>
    /// Trava o login após várias tentativas erradas do mesmo e-mail a partir do mesmo IP.
    /// Usa os dois juntos para que ninguém consiga travar a conta de outra pessoa de longe.
    /// A contagem fica na memória e zera quando a API reinicia.
    /// </summary>
    public class LimiteLoginService
    {
        public const int MaximoTentativas = 5;
        public const int JanelaMinutos = 15;

        private readonly IMemoryCache cache;
        private readonly object trava = new();

        public LimiteLoginService(IMemoryCache cache)
        {
            this.cache = cache;
        }

        /// <summary>Conta a tentativa antes de conferir a senha. Devolve false se já passou do limite.</summary>
        public bool RegistrarTentativa(string email, HttpContext http)
        {
            string chave = Chave(email, http);

            lock (trava)
            {
                if (!cache.TryGetValue(chave, out int[]? contador) || contador == null)
                {
                    contador = new int[1];
                    cache.Set(chave, contador, TimeSpan.FromMinutes(JanelaMinutos));
                }

                return ++contador[0] <= MaximoTentativas;
            }
        }

        /// <summary>Login certo: a contagem recomeça do zero.</summary>
        public void Limpar(string email, HttpContext http)
        {
            lock (trava)
                cache.Remove(Chave(email, http));
        }

        private static string Chave(string email, HttpContext http)
        {
            // Em produção a API fica atrás do Cloudflare, que informa o IP real neste header.
            string? ip = http.Request.Headers["CF-Connecting-IP"].FirstOrDefault()
                ?? http.Connection.RemoteIpAddress?.ToString();

            return $"login:{ip}:{email.Trim().ToLower()}";
        }
    }
}
