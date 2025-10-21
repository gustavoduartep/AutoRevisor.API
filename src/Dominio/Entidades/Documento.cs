namespace AutoRevisor.Dominio.Entidades;

public class Documento
{
  public int Id { get; set; }
  public string NomeOriginal { get; set; } = null!;
  public string Hash { get; set; } = null!;
  public string Caminho { get; set; } = null!;
  public long Tamanho { get; set; }
  public string Status { get; set; } = "Enviado";
}
