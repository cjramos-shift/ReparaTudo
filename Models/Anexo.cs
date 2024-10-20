using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

[Table("ANEXO")]
public class Anexo
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [DisplayName("Nome do arquivo")]
    [Column("NOME")]
    public string Nome { get; set; }

    [Required]
    [MaxLength(150)]
    [DisplayName("Caminho do diretório")]
    [Column("DIRETORIO")]
    public string Diretorio { get; set; }

    [Required]
    [MaxLength(10)]
    [Column("EXTENSAO")]
    public string Extensao { get; set; }

    [Required]
    [Column("DT_CRIACAO")]
    public DateTime DataCriacao { get; set; } = DateTime.Now;
}
