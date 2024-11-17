using System.ComponentModel.DataAnnotations;

namespace ReparaTudo;

public class Parametro
{
    [Key]
    public string Nome { get; set; }
    public string Valor { get; set; }
    public string? Descricao { get; set; }
    public bool Ativo { get; set; }
}
