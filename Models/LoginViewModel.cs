using System.ComponentModel.DataAnnotations;

namespace ReparaTudo;

public class LoginViewModel
{
    [Required(ErrorMessage = "Campo obrigatório.")]
    [Display(Name = "Usuário")]
    public string Username { get; set; }

    [Required(ErrorMessage = "Campo obrigatório.")]
    [Display(Name = "Senha")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Display(Name = "Lembrar-me")]
    public bool RememberMe { get; set; }
}
