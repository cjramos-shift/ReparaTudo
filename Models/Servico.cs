using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

[Table("SERVICO")]
public class Servico
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [MaxLength(100)]
    [Column("DESCRICAO")]
    public string Descricao { get; set; }

    [Column("ATIVO")]
    public bool Ativo { get; set; }

    [Column("DT_CRIACAO")]
    public DateTime DataCriacao { get; set; } = DateTime.Now;
}