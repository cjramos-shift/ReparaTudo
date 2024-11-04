namespace ReparaTudo;

public class OcorrenciaViewModel
{
    public int OcorrenciaId { get; set; }
    public int HistoricoId { get; set; }
    public string? Status { get; set; }
    public int? Responsavel { get; set; }
    public string Cliente { get; set; }
    public string? HistoricoDescricao { get; set; }
}
