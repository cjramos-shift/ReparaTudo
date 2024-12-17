using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

public class V_Clientes
{
    [Key]
    public int ClienteId { get; set; }
    public string Nome { get; set; }
    public string Cpf { get; set; }
    public string? Telefone { get; set; }
    public string Celular { get; set; }
    public string? Email { get; set; }
    public bool Ativo { get; set; }
    public DateTime DataCriacao { get; set; }
}
