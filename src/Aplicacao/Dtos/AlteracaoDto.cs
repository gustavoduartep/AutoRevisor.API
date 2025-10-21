namespace AutoRevisor.Aplicacao.Dtos;

public class AlteracaoDto
{
  public int Id { get; set; }
  public int DocumentoId { get; set; }
  public string OrigemEncontrada { get; set; } = null!;
  public string? DestinoSugerido { get; set; }
  public double Confianca { get; set; }
  public string Estado { get; set; } = "PENDENTE";
}
