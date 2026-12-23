using System.ComponentModel.DataAnnotations;

namespace GestaoOscAPI.Models.Requests
{
    /// <summary>Dados para emitir uma ordem de serviço.</summary>
    public class CriarOscRequest 
    {
        /// <summary>O problema encontrado.</summary>
        /// <example>Vazamento de óleo no cabeçote</example>
        [Required(ErrorMessage = "Informe a descrição do problema.")]
        [StringLength(2000, ErrorMessage = "Use no máximo 2000 caracteres.")]
        public string Descricao { get; set; } = string.Empty;

        /// <summary>Equipamento afetado.</summary>
        /// <example>Torno CNC Romi Centur 30D</example>
        [Required(ErrorMessage = "Informe o equipamento.")]
        [StringLength(2000, ErrorMessage = "Use no máximo 2000 caracteres.")]
        public string Equipamento { get; set; } = string.Empty;

        /// <summary>O que já foi feito para conter ou corrigir o problema.</summary>
        /// <example>Máquina bloqueada e bandeja de contenção instalada.</example>
        [Required(ErrorMessage = "Informe a ação tomada.")]
        [StringLength(2000, ErrorMessage = "Use no máximo 2000 caracteres.")]
        public string AcaoTomada { get; set; } = string.Empty;
    }
}

