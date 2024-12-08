using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

[Table("OCORRENCIA_HISTORICO")]
public class OcorrenciaHistorico
{
    [Key]
    [Column("ID")] 
    public int Id { get; set; }

    [Column("OCORRENCIA")]
    public int Ocorrencia { get; set; }

    [Column("HISTORICO")]
    public int? Historico { get; set; }

    [Column("ANEXO")]
    public int? Anexo { get; set; }

    // public Ocorrencia? OcorrenciaNavigation { get; set; }  // Propriedade de navegação
    // public Historico? HistoricoNavigation { get; set; }    // Propriedade de navegação
    
}