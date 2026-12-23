namespace GestaoOscAPI.Models.Requests
{
    /// <summary>Dados para emitir uma ordem de serviço.</summary>
    public class CriarOscRequest 
    {
        /// <summary>O problema encontrado.</summary>
        /// <example>Vazamento de óleo no cabeçote</example>
        public string Descricao { get; set; } = string.Empty;

        /// <summary>Equipamento afetado.</summary>
        /// <example>Torno CNC Romi Centur 30D</example>
        public string Equipamento { get; set; } = string.Empty;

        /// <summary>O que já foi feito para conter ou corrigir o problema.</summary>
        /// <example>Máquina bloqueada e bandeja de contenção instalada.</example>
        public string AcaoTomada { get; set; } = string.Empty;

        /// <summary>Id do usuário que está emitindo a ordem.</summary>
        /// <example>5</example>
        public int UsuarioLogadoId { get; set; }

    }
}

