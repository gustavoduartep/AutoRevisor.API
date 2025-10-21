using AutoRevisor.Dominio.Entidades;
using AutoRevisor.Infra.Persistencia;

namespace AutoRevisor.Infra.Servicos;

public interface IAuditoriaServico
{
  Task RegistrarAsync(string usuario, string acao, string detalhe, string? ip = null);
}

public class AuditoriaServico : IAuditoriaServico
{
  private readonly AutoRevisorContext _context;

  public AuditoriaServico(AutoRevisorContext context)
  {
    _context = context;
  }

  public async Task RegistrarAsync(string usuario, string acao, string detalhe, string? ip = null)
  {
    var log = new AuditoriaLog
    {
      Usuario = usuario,
      Acao = acao,
      Detalhe = detalhe,
      Data = DateTime.UtcNow,
      Ip = ip
    };
    _context.AuditoriaLogs.Add(log);
    await _context.SaveChangesAsync();
  }
}
