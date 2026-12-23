using GestaoOscAPI.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoOscAPI.Models.Entities
{
    public class Osc
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string Equipamento { get; set; } = string.Empty;
        public string AcaoTomada {  get; set; } = string.Empty;
        public DateTime DataEmissao { get; set; }
        // [ConcurrencyCheck]: o UPDATE só vale se ninguém mudou estes campos desde a leitura.
        // Sem isso, duas assinaturas ao mesmo tempo se sobrescreviam e uma sumia.
        [ConcurrencyCheck]
        public StatusOsc Status { get; set; }

        public int EmitenteId { get; set; }
        public string EmitenteNome { get; set; } = string.Empty;
        public string EmitenteSetor { get; set; } = string.Empty;

        [ConcurrencyCheck]
        public bool QualidadeAssinou { get; set; } = false;
        [ConcurrencyCheck]
        public bool EngenhariaAssinou { get; set; } = false;
        [ConcurrencyCheck]
        public bool ProducaoAssinou { get; set; } = false;
    }
}
