using System.ComponentModel.DataAnnotations;

namespace ReparaTudo;

public class P_BUSCA_OCORRENCIA
{
    [Key]
    public int IdOcorrencia { get; set; }
    public int IdStatus { get; set; }
    public string Status { get; set; }
    public int? IdResponsavel { get; set; }
    public string? Responsavel { get; set; }
    public string Cliente { get; set; }
    public string CPF { get; set; }
    public string? Telefone { get; set; }
    public string Celular { get; set; }
    public string? Email { get; set; }
    public string CEP { get; set; }
    public string Estado { get; set; }
    public string Cidade { get; set; }
    public string Logradouro { get; set; }
    public string Bairro { get; set; }
    public string Numero { get; set; }
    public string? Complemento { get; set; }
    public int? IdGrupo { get; set; }
    public int? IdServico { get; set; }
    public string? Grupo { get; set; }
    public string? Servico { get; set; }
    public DateTime DataCriacao { get; set; }
}