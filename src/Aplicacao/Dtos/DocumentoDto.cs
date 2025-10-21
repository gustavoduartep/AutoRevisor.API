namespace AutoRevisor.Aplicacao.Dtos;

public class DocumentoDto
{
  public int Id { get; set; }
  public string NomeOriginal { get; set; } = null!;
  public string Hash { get; set; } = null!;
  public long Tamanho { get; set; }
}
