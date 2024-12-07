namespace ReparaTudo;

public class UsuarioGridViewModel
{
    public int Id { get; set; }
    public string Login { get; set; }
    public string? Nome { get; set; }
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public List<string> Perfis { get; set; } = new List<string>();
}

