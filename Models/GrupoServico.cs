using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

[Table("GRUPO_SERVICO")]
public class GrupoServico
{
    [Key]
    [Column("ID")] 
    public int Id { get; set; }

    [Column("GRUPO")]
    public int IdGrupo { get; set; }

    [Column("SERVICO")]
    public int IdServico { get; set; }
    // public Grupo? Grupo { get; set; }  // Propriedade de navegação
    // public Servico? Servico { get; set; }    // Propriedade de navegação
}