using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

[Table("ENDERECO_CLIENTE")]
public class EnderecoCliente
{
    [Key]
    [Column("ID")] 
    public int Id { get; set; }

    [Column("ENDERECO")]
    public int IdEndereco { get; set; }

    [Column("CLIENTE")]
    public int IdCliente { get; set; }
    // public Endereco? Endereco { get; set; }  // Propriedade de navegação
    // public Cliente? Cliente { get; set; }    // Propriedade de navegação
}