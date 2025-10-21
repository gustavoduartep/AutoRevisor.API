using AutoRevisor.Infra.Persistencia;
using AutoRevisor.Dominio.Entidades;
using AutoRevisor.Infra.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace AutoRevisor.Api.Controllers;

[ApiController]
[Route("api/dicionarios/{dicionarioId}/entradas")]
public class EntradasDicionarioController : ControllerBase
{
  private readonly AutoRevisorContext _context;
  private readonly IAuditoriaServico _auditoria;

  public EntradasDicionarioController(AutoRevisorContext context, IAuditoriaServico auditoria)
  {
    _context = context;
    _auditoria = auditoria;
  }

  [HttpGet]
  public IActionResult GetAll(int dicionarioId) => Ok(_context.EntradasDicionario.Where(e => e.DicionarioId == dicionarioId).ToList());

  [HttpPost]
  public async Task<IActionResult> Criar(int dicionarioId, [FromBody] EntradaDicionario dto)
  {
    dto.DicionarioId = dicionarioId;
    _context.EntradasDicionario.Add(dto);
    await _context.SaveChangesAsync();
    try { await _auditoria.RegistrarAsync(User?.Identity?.Name ?? "anonimo", "CRIAR_ENTRADA", $"EntradaId={dto.Id};DicionarioId={dicionarioId}", HttpContext.Connection.RemoteIpAddress?.ToString()); } catch { }
    return CreatedAtAction(nameof(GetAll), new { dicionarioId }, dto);
  }

  [HttpPut("{id}")]
  public async Task<IActionResult> Atualizar(int dicionarioId, int id, [FromBody] EntradaDicionario dto)
  {
    var ent = await _context.EntradasDicionario.FindAsync(id);
    if (ent == null) return NotFound();
    ent.Origem = dto.Origem;
    ent.Destino = dto.Destino;
    ent.Apagar = dto.Apagar;
    ent.EhFrase = dto.EhFrase;
    ent.Observacao = dto.Observacao;
    await _context.SaveChangesAsync();
    try { await _auditoria.RegistrarAsync(User?.Identity?.Name ?? "anonimo", "ATUALIZAR_ENTRADA", $"EntradaId={id};DicionarioId={dicionarioId}", HttpContext.Connection.RemoteIpAddress?.ToString()); } catch { }
    return NoContent();
  }

  [HttpDelete("{id}")]
  public async Task<IActionResult> Remover(int dicionarioId, int id)
  {
    var ent = await _context.EntradasDicionario.FindAsync(id);
    if (ent == null) return NotFound();
    _context.EntradasDicionario.Remove(ent);
    await _context.SaveChangesAsync();
    try { await _auditoria.RegistrarAsync(User?.Identity?.Name ?? "anonimo", "REMOVER_ENTRADA", $"EntradaId={id};DicionarioId={dicionarioId}", HttpContext.Connection.RemoteIpAddress?.ToString()); } catch { }
    return NoContent();
  }
}
