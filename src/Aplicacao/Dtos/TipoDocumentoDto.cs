namespace AutoRevisor.Aplicacao.Dtos;

public class TipoDocumentoDto
{
  public int Id { get; set; }
  public string Nome { get; set; } = null!;
  public bool Ativo { get; set; }
}
