using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

[Table("ENDERECO")]
public class Endereco
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [MaxLength(10)]
    [Column("CEP")]
    public string CEP { get; set; }

    [MaxLength(45)]
    [Column("ESTADO")]
    public string Estado { get; set; }

    [MaxLength(45)]
    [Column("CIDADE")]
    public string Cidade { get; set; }

    [MaxLength(100)]
    [Column("LOGRADOURO")]
    public string Logradouro { get; set; }

    [MaxLength(45)]
    [Column("BAIRRO")]
    public string Bairro { get; set; }

    [MaxLength(10)]
    [Column("NUMERO")]
    public string Numero { get; set; }

    [MaxLength(100)]
    [Column("COMPLEMENTO")]
    public string? Complemento { get; set; }

    [Column("ATIVO")]
    public bool Ativo { get; set; }
    
    [Column("DT_CRIACAO")]
    public DateTime DataCriacao { get; set; } = DateTime.Now;
}