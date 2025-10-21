namespace AutoRevisor.Dominio.Entidades;

public class Dicionario
{
  public int Id { get; set; }
  public string Nome { get; set; } = null!;
  public string Versao { get; set; } = "1.0";
  public string Status { get; set; } = "Rascunho";
  public DateTime? DataPublicacao { get; set; }
}
