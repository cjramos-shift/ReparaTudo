using System.ComponentModel.DataAnnotations;

namespace ReparaTudo;

public class UsuarioViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O login é obrigatório.")]
    [StringLength(45, ErrorMessage = "O login pode ter no máximo 45 caracteres.")]
    public string Login { get; set; }

    [Required(ErrorMessage = "A senha é obrigatória.")]
    [StringLength(15, ErrorMessage = "A senha pode ter no máximo 15 caracteres.")]
    public string Senha { get; set; }

    [EmailAddress(ErrorMessage = "Informe um email válido.")]
    public string? Email { get; set; }

    [StringLength(150)]
    public string? Nome { get; set; }

    [StringLength(20)]
    public string? Telefone { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.Now;

    public List<int> SelectedPerfilIds { get; set; } = new List<int>();
}

