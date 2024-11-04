using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

[Table("CLIENTE")]
public class Cliente
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Required(ErrorMessage = "CPF Inválido")]
    [MaxLength(11)]
    [Column("CPF")]
    public string CPF { get; set; }

    [Required(ErrorMessage = "Nome Inválido")]
    [MaxLength(150)]
    [Column("NOME")]
    public string Nome { get; set; }

    [MaxLength(20)]
    [Column("TELEFONE")]
    public string? Telefone { get; set; }

    [MaxLength(20)]
    [Column("CELULAR")]
    public string Celular { get; set; }

    [Required(ErrorMessage = "E-mail Inválido")]
    [MaxLength(50)]
    [Column("EMAIL")]
    public string? Email { get; set; }

    [Column("ATIVO")]
    public bool Ativo { get; set; }

    [Column("DT_CRIACAO")]
    public DateTime DataCriacao { get; set; } = DateTime.Now;
}