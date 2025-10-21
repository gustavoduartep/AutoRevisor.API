namespace AutoRevisor.Dominio.Entidades;

public class Alteracao
{
  public int Id { get; set; }
  public int DocumentoId { get; set; }
  public int? EntradaDicionarioId { get; set; }
  public string Tipo { get; set; } = "DICIONARIO";
  public string OrigemEncontrada { get; set; } = null!;
  public string? DestinoSugerido { get; set; }
  public string? SecaoOuLinha { get; set; }
  public string? ContextoAntes { get; set; }
  public string? ContextoDepois { get; set; }
  public double Confianca { get; set; }
  public string Estado { get; set; } = "PENDENTE";
  public int OffsetInicio { get; set; }
  public int OffsetFim { get; set; }
}
