using System.ComponentModel.DataAnnotations;

namespace ReparaTudo;

public class NovoOrcamentoViewModel
{
    [MaxLength(100)]
    public string nome { get; set; }

    [MaxLength(11)]
    public string cpf { get; set; }

    [MaxLength(20)]
    public string? telefone { get; set; }

    [MaxLength(20)]
    public string celular { get; set; }

    [MaxLength(50)]
    public string? email { get; set; }

    [MaxLength(10)]
    public string cep { get; set; }

    [MaxLength(45)]
    public string estado { get; set; }

    [MaxLength(45)]
    public string cidade { get; set; }

    [MaxLength(100)]
    public string logradouro { get; set; }

    [MaxLength(100)]
    public string? complemento { get; set; }

    [MaxLength(45)]
    public string bairro { get; set; }

    [MaxLength(10)]
    public string numero { get; set; }

    [MaxLength(500)]
    public string descricao { get; set; }
}
