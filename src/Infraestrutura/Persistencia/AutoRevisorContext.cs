using AutoRevisor.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace AutoRevisor.Infra.Persistencia;

public class AutoRevisorContext : DbContext
{
  public AutoRevisorContext(DbContextOptions<AutoRevisorContext> options) : base(options) { }

  public DbSet<TipoDocumento> TiposDocumento => Set<TipoDocumento>();
  public DbSet<Dicionario> Dicionarios => Set<Dicionario>();
  public DbSet<EntradaDicionario> EntradasDicionario => Set<EntradaDicionario>();
  public DbSet<Documento> Documentos => Set<Documento>();
  public DbSet<Alteracao> Alteracoes => Set<Alteracao>();
  public DbSet<Revisao> Revisoes => Set<Revisao>();
  public DbSet<AuditoriaLog> AuditoriaLogs => Set<AuditoriaLog>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<TipoDocumento>().HasData(new TipoDocumento { Id = 1, Nome = "Todos os documentos", Ativo = true });
  }
}
