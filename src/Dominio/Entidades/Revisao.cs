namespace AutoRevisor.Dominio.Entidades;

public class Revisao
{
  public int Id { get; set; }
  public int DocumentoId { get; set; }
  public int TotalEncontradas { get; set; }
  public int Aprovadas { get; set; }
  public int Reprovadas { get; set; }
  public double ConfiancaMedia { get; set; }
  public DateTime Data { get; set; }
}
