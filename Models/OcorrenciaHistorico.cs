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
    public int IdOcorrencia { get; set; }

    [Column("HISTORICO")]
    public int IdHistorico { get; set; }

    [Column("ANEXO")]
    public int? IdAnexo { get; set; }
}