using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

[Table("PERFIL")]
public class Perfil
{
    [Key]
    [Column("ID")] 
    public int Id { get; set; }

    [MaxLength(50)]
    [Column("DESCRICAO")]
    public string Descricao { get; set; }
}
