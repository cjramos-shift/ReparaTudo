using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReparaTudo;

public class V_EnderecoCliente
{
    [Key]
    public int ClienteId { get; set; }
    public int EnderecoId { get; set; }
    public string Nome { get; set; }
    public string Cpf { get; set; }
    public string? Telefone { get; set; }
    public string Celular { get; set; }
    public string? Email { get; set; }
    public bool Ativo { get; set; }
    public DateTime DataCriacaoCliente { get; set; }
    public string Cep { get; set; }
    public string Estado { get; set; }
    public string Cidade { get; set; }
    public string Logradouro { get; set; }
    public string Bairro { get; set; }
    public string Numero { get; set; }
    public string? Complemento { get; set; }
    public DateTime DataCriacaoEndereco { get; set; }
}
