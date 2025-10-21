namespace AutoRevisor.Dominio.Entidades;

public class EntradaDicionario
{
  public int Id { get; set; }
  public int DicionarioId { get; set; }
  public int? TipoDocumentoId { get; set; }
  public string Origem { get; set; } = null!;
  public string? Destino { get; set; }
  public bool Apagar { get; set; }
  public bool EhFrase { get; set; }
  public string? Observacao { get; set; }
}
