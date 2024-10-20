using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

[Table("OCORRENCIA")]
public class Ocorrencia
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("GRUPO_SERVICO")]
    public int? IdGrupoServico { get; set; }

    [Column("STATUS")]
    public int? IdStatus { get; set; }

    [Column("RESPONSAVEL")]
    public int? IdResponsavel { get; set; }

    [Column("ENDERECO_CLIENTE")]
    public int? IdEnderecoCliente { get; set; }

    [Column("DT_CRIACAO")]
    public DateTime DataCriacao { get; set; } = DateTime.Now;
}