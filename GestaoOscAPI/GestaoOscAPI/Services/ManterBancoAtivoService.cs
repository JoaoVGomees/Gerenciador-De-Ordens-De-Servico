using GestaoOscAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace GestaoOscAPI.Services
{
    /// <summary>
    /// O Oracle Always Free desliga o banco após 7 dias sem uso.
    /// Este serviço faz uma consulta leve quando a API sobe e depois a cada 12 horas,
    /// para o banco nunca chegar a esse limite enquanto a API estiver no ar.
    /// </summary>
    public class ManterBancoAtivoService : BackgroundService
    {
        private static readonly TimeSpan Intervalo = TimeSpan.FromHours(12);

        private readonly IServiceScopeFactory scopeFactory;
        private readonly ILogger<ManterBancoAtivoService> logger;

        public ManterBancoAtivoService(IServiceScopeFactory scopeFactory, ILogger<ManterBancoAtivoService> logger)
        {
            this.scopeFactory = scopeFactory;
            this.logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Devolve o controle na hora: o driver do Oracle pode bloquear a thread
            // ao conectar, e isso não pode atrasar a subida da API.
            await Task.Yield();

            using var timer = new PeriodicTimer(Intervalo);

            try
            {
                do
                {
                    await ConsultarBanco(stoppingToken);
                }
                while (await timer.WaitForNextTickAsync(stoppingToken));
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // A API está sendo desligada.
            }
        }

        private async Task ConsultarBanco(CancellationToken stoppingToken)
        {
            try
            {
                // O AppDbContext é scoped e este serviço é singleton, por isso o escopo próprio.
                using var scope = scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                await context.Database.ExecuteSqlRawAsync("SELECT 1 FROM DUAL", stoppingToken);
                logger.LogInformation("Keep-alive: o banco respondeu.");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Uma falha aqui não derruba a API; a próxima tentativa é no próximo intervalo.
                logger.LogWarning(ex, "Keep-alive: o banco não respondeu. Verifique se ele está ligado no Oracle Cloud.");
            }
        }
    }
}
