using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

[Table("GRUPO")]
public class Grupo
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("DESCRICAO")]
    [MaxLength(100)]
    public string Descricao { get; set; }

    [Column("ATIVO")]
    public bool Ativo { get; set; }

    [Column("DT_CRIACAO")]
    public DateTime DataCriacao { get; set; } = DateTime.Now;
}