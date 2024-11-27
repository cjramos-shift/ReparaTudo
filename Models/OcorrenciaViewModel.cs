using System.ComponentModel.DataAnnotations;

namespace ReparaTudo;

public class OcorrenciaViewModel
{
    public int IdOcorrencia { get; set; }
    public int? IdHistorico { get; set; }

    [Required(ErrorMessage = "Por favor, selecione um status.")]
    [Range(1, int.MaxValue, ErrorMessage = "Por favor, selecione um status válido.")]
    public int IdStatus { get; set; }
    public string? Status { get; set; }
    public int? IdResponsavel { get; set; }
    public string? Responsavel { get; set; }
    public string? Cliente { get; set; }
    public string? CPF { get; set; }
    public string? Telefone { get; set; }
    public string? Celular { get; set; }
    public string? Email { get; set; }
    public string? CEP { get; set; }
    public string? Estado { get; set; }
    public string? Cidade { get; set; }
    public string? Logradouro { get; set; }
    public string? Bairro { get; set; }
    public string? Numero { get; set; }

    [Required(ErrorMessage = "Por favor, selecione um grupo.")]
    [Range(1, int.MaxValue, ErrorMessage = "Por favor, selecione um grupo válido.")]
    public int IdGrupo { get; set; }
    public string? Grupo { get; set; }

    [Required(ErrorMessage = "Por favor, selecione um serviço.")]
    [Range(1, int.MaxValue, ErrorMessage = "Por favor, selecione um serviço válido.")]
    public int IdServico { get; set; }
    public string? Servico { get; set; }
    public string? Complemento { get; set; }
    public string? HistoricoDescricao { get; set; }
    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    public DateTime DataCriacao { get; set; }
}
