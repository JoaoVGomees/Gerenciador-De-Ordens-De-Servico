using GestaoOscAPI.Models.Entities;
using GestaoOscAPI.Models.Enums;

namespace GestaoOscAPI.Models.Responses
{
    /// <summary>Ordem de serviço com a situação atual e as assinaturas de cada setor.</summary>
    public class OscResponse
    {
        /// <summary>Número da ordem.</summary>
        /// <example>46</example>
        public int Id { get; set; }

        /// <summary>O problema encontrado.</summary>
        /// <example>Vazamento de óleo no cabeçote</example>
        public string Descricao { get; set; } = string.Empty;

        /// <summary>Equipamento afetado.</summary>
        /// <example>Torno CNC Romi Centur 30D</example>
        public string Equipamento { get; set; } = string.Empty;

        /// <summary>O que já foi feito para conter ou corrigir o problema.</summary>
        /// <example>Máquina bloqueada e bandeja de contenção instalada.</example>
        public string AcaoTomada {  get; set; } = string.Empty;

        /// <summary>
        /// Momento da emissão, em UTC. Na consulta a data vem sem o "Z" no final,
        /// então quem consome precisa tratá-la como UTC.
        /// </summary>
        /// <example>2026-12-23T17:30:15.3892239</example>
        public DateTime DataEmissao { get; set; }

        /// <summary>Etapa do fluxo em que a ordem está.</summary>
        public StatusOsc Status { get; set; }

        /// <summary>Id do usuário que emitiu a ordem.</summary>
        /// <example>5</example>
        public int EmitenteId { get; set; }

        /// <summary>Nome do emitente no momento da emissão.</summary>
        /// <example>Renata Azevedo</example>
        public string EmitenteNome { get; set; } = string.Empty;

        /// <summary>Setor do emitente no momento da emissão.</summary>
        /// <example>Nenhum</example>
        public string EmitenteSetor { get; set; } = string.Empty;

        /// <summary>Verdadeiro depois que alguém do setor de Qualidade assina.</summary>
        /// <example>false</example>
        public bool QualidadeAssinou { get; set; }

        /// <summary>Verdadeiro depois que alguém do setor de Engenharia assina.</summary>
        /// <example>true</example>
        public bool EngenhariaAssinou { get; set; }

        /// <summary>Verdadeiro depois que alguém do setor de Produção assina.</summary>
        /// <example>false</example>
        public bool ProducaoAssinou { get; set; }

        public static OscResponse FromOsc(Osc osc)
        {


            return new OscResponse
            {
                Id = osc.Id,
                Descricao = osc.Descricao,
                Equipamento = osc.Equipamento,
                DataEmissao = osc.DataEmissao,
                AcaoTomada = osc.AcaoTomada,
                Status = osc.Status,
                EmitenteId = osc.EmitenteId,
                EmitenteNome = osc.EmitenteNome,
                EmitenteSetor = osc.EmitenteSetor,
                QualidadeAssinou = osc.QualidadeAssinou,
                EngenhariaAssinou = osc.EngenhariaAssinou,
                ProducaoAssinou = osc.ProducaoAssinou

            };
        }
    }
}
