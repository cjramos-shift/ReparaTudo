using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace ReparaTudo;

[Table("USUARIO")]
public class Usuario
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [MaxLength(45)]
    [Column("LOGIN")]
    [NotNull]
    [Required]
    public string Login { get; set; }

    [MaxLength(15)]
    [Column("SENHA")]
    [NotNull]
    [Required]
    public string Senha { get; set; }

    [MaxLength(100)]
    [Column("EMAIL")]
    public string? Email { get; set; }

    [MaxLength(150)]
    [Column("NOME")]
    public string? Nome { get; set; }

    [MaxLength(20)]
    [Column("TELEFONE")]
    public string? Telefone { get; set; }

    [Column("DT_CRIACAO")]
    public DateTime DataCriacao { get; set; } = DateTime.Now;
}