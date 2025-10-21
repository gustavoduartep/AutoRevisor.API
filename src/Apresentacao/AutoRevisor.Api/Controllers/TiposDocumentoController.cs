using AutoRevisor.Infra.Persistencia;
using AutoRevisor.Dominio.Entidades;
using AutoRevisor.Infra.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace AutoRevisor.Api.Controllers;

[ApiController]
[Route("api/tipos-documento")]
public class TiposDocumentoController : ControllerBase
{
  private readonly AutoRevisorContext _context;
  private readonly IAuditoriaServico _auditoria;

  public TiposDocumentoController(AutoRevisorContext context, IAuditoriaServico auditoria)
  {
    _context = context;
    _auditoria = auditoria;
  }

  [HttpGet]
  public IActionResult GetAll() => Ok(_context.TiposDocumento.ToList());

  [HttpPost]
  public async Task<IActionResult> Criar([FromBody] TipoDocumento dto)
  {
    _context.TiposDocumento.Add(dto);
    await _context.SaveChangesAsync();
    try { await _auditoria.RegistrarAsync(User?.Identity?.Name ?? "anonimo", "CRIAR_TIPO_DOCUMENTO", $"TipoId={dto.Id}", HttpContext.Connection.RemoteIpAddress?.ToString()); } catch { }
    return CreatedAtAction(nameof(GetAll), new { id = dto.Id }, dto);
  }

  [HttpDelete("{id}")]
  public async Task<IActionResult> Remover(int id)
  {
    var t = await _context.TiposDocumento.FindAsync(id);
    if (t == null) return NotFound();
    _context.TiposDocumento.Remove(t);
    await _context.SaveChangesAsync();
    try { await _auditoria.RegistrarAsync(User?.Identity?.Name ?? "anonimo", "REMOVER_TIPO_DOCUMENTO", $"TipoId={id}", HttpContext.Connection.RemoteIpAddress?.ToString()); } catch { }
    return NoContent();
  }
}
