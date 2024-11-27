using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

public class Log
{
    [Key]
    public int Id { get; set; }
    public string? Codigo { get; set; }
    public int Tipo { get; set; }
    public string? Usuario { get; set; }
    public string? Descricao { get; set; }
    public string? Url { get; set; }
    [Column("DT_LOG")]
    public DateTime DataLog { get; set; } = DateTime.Now;
}
