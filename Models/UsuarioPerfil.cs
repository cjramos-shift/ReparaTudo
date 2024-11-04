using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

[Table("USUARIO_PERFIL")]
public class UsuarioPerfil
{
    [Key] 
    [Column("ID")] 
    public int Id { get; set; }

    [Column("USUARIO")]
    public int IdUsuario { get; set; }

    [Column("PERFIL")]
    public int IdPerfil { get; set; }
    
    // public Usuario? Usuario { get; set; }  // Propriedade de navegação
    // public Perfil? Perfil { get; set; }    // Propriedade de navegação
}