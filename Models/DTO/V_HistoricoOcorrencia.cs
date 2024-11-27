using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

public class V_HistoricoOcorrencia
{
    [Key]
    public int Ocorrencia { get; set; }
    public string Grupo { get; set; }
    public string Servico { get; set; }
    public string? Comentario { get; set; }

    [Column("DATA_OCORRENCIA")]
    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    public DateTime DataOcorrencia { get; set; }
}
