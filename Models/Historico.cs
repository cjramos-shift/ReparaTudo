using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

[Table("HISTORICO")]
public class Historico
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("GRUPO")]
    public int? Grupo { get; set; }

    [Column("SERVICO")]
    public int? Servico { get; set; }

    [MaxLength(500)]
    [Column("DESCRICAO")]
    public string? Descricao { get; set; }

    [Column("DT_CRIACAO")]
    public DateTime DataCriacao { get; set; } = DateTime.Now;
}