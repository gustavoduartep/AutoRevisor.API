namespace AutoRevisor.Dominio.Entidades;

public class TipoDocumento
{
  public int Id { get; set; }
  public string Nome { get; set; } = null!;
  public bool Ativo { get; set; }
}
