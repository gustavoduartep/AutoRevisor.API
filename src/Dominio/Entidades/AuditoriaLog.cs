namespace AutoRevisor.Dominio.Entidades;

public class AuditoriaLog
{
  public int Id { get; set; }
  public string Usuario { get; set; } = null!;
  public string Acao { get; set; } = null!;
  public string? Detalhe { get; set; }
  public DateTime Data { get; set; }
  public string? Ip { get; set; }
}
