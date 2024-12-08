using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ReparaTudo;

[Table("STATUS")]
public class Status
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [MaxLength(50)]
    [Column("DESCRICAO")]
    [Required(ErrorMessage = "Campo obrigatório.")]
    public string Descricao { get; set; }

    [Column("ATIVO")]
    public bool Ativo { get; set; }
}