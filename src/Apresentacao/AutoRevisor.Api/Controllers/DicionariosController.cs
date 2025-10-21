using AutoRevisor.Infra.Persistencia;
using AutoRevisor.Dominio.Entidades;
using AutoRevisor.Infra.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace AutoRevisor.Api.Controllers;

[ApiController]
[Route("api/dicionarios")]
public class DicionariosController : ControllerBase
{
  private readonly AutoRevisorContext _context;
  private readonly IAuditoriaServico _auditoria;

  public DicionariosController(AutoRevisorContext context, IAuditoriaServico auditoria)
  {
    _context = context;
    _auditoria = auditoria;
  }

  [HttpGet]
  public IActionResult GetAll() => Ok(_context.Dicionarios.ToList());

  [HttpPost]
  public async Task<IActionResult> Criar([FromBody] Dicionario dto)
  {
    _context.Dicionarios.Add(dto);
    await _context.SaveChangesAsync();
    try { await _auditoria.RegistrarAsync(User?.Identity?.Name ?? "anonimo", "CRIAR_DICIONARIO", $"DicionarioId={dto.Id}", HttpContext.Connection.RemoteIpAddress?.ToString()); } catch { }
    return CreatedAtAction(nameof(GetAll), new { id = dto.Id }, dto);
  }

  [HttpPut("{id}")]
  public async Task<IActionResult> Atualizar(int id, [FromBody] Dicionario dto)
  {
    var ent = await _context.Dicionarios.FindAsync(id);
    if (ent == null) return NotFound();
    ent.Nome = dto.Nome;
    ent.Versao = dto.Versao;
    ent.Status = dto.Status;
    ent.DataPublicacao = dto.DataPublicacao;
    await _context.SaveChangesAsync();
    try { await _auditoria.RegistrarAsync(User?.Identity?.Name ?? "anonimo", "ATUALIZAR_DICIONARIO", $"DicionarioId={id}", HttpContext.Connection.RemoteIpAddress?.ToString()); } catch { }
    return NoContent();
  }

  [HttpDelete("{id}")]
  public async Task<IActionResult> Remover(int id)
  {
    var ent = await _context.Dicionarios.FindAsync(id);
    if (ent == null) return NotFound();
    _context.Dicionarios.Remove(ent);
    await _context.SaveChangesAsync();
    try { await _auditoria.RegistrarAsync(User?.Identity?.Name ?? "anonimo", "REMOVER_DICIONARIO", $"DicionarioId={id}", HttpContext.Connection.RemoteIpAddress?.ToString()); } catch { }
    return NoContent();
  }
}
