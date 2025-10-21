using AutoRevisor.Aplicacao.Dtos;
using AutoRevisor.Aplicacao.Servicos;
using AutoRevisor.Infra.Servicos;
using Microsoft.AspNetCore.Mvc;

namespace AutoRevisor.Api.Controllers;

[ApiController]
[Route("api/revisor")]
public class RevisorController : ControllerBase
{
  private readonly RevisorAplicacaoServico _servico;
  private readonly IDocumentoServicoOpenXml _docServico;
  private readonly IAuditoriaServico _auditoria;

  public RevisorController(RevisorAplicacaoServico servico, IDocumentoServicoOpenXml docServico, IAuditoriaServico auditoria)
  {
    _servico = servico;
    _docServico = docServico;
    _auditoria = auditoria;
  }

  [HttpPost("upload")]
  [Consumes("multipart/form-data")]
  [ProducesResponseType(typeof(DocumentoDto), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(object), StatusCodes.Status415UnsupportedMediaType)]
  public async Task<IActionResult> Upload([FromForm] IFormFile arquivo)
  {
    if (arquivo == null) return BadRequest();
    var nome = arquivo.FileName;
    var ext = Path.GetExtension(nome).ToLowerInvariant();
    if (ext == ".doc")
    {
      return StatusCode(415, new { codigo = "FORMATO_NAO_SUPORTADO", mensagem = "O formato .doc não é suportado. Abra no Word e use 'Salvar como' .docx antes de enviar." });
    }

    if (ext != ".docx")
    {
      return StatusCode(415, new { codigo = "FORMATO_NAO_SUPORTADO", mensagem = "Apenas .docx é suportado." });
    }

    var mime = arquivo.ContentType;
    if (mime != "application/vnd.openxmlformats-officedocument.wordprocessingml.document" && mime != "application/zip")
    {
      return StatusCode(415, new { codigo = "FORMATO_NAO_SUPORTADO", mensagem = "MIME inválido para .docx." });
    }

    using var ms = new MemoryStream();
    await arquivo.CopyToAsync(ms);
    ms.Position = 0;
    try
    {
      using var zip = new System.IO.Compression.ZipArchive(ms, System.IO.Compression.ZipArchiveMode.Read, true);
      var hasContentTypes = zip.GetEntry("[Content_Types].xml") != null;
      var hasWord = zip.Entries.Any(e => e.FullName.StartsWith("word/"));
      if (!hasContentTypes || !hasWord)
      {
        return StatusCode(415, new { codigo = "FORMATO_NAO_SUPORTADO", mensagem = "Arquivo não aparenta ser um .docx válido." });
      }
    }
    catch
    {
      return StatusCode(415, new { codigo = "FORMATO_NAO_SUPORTADO", mensagem = "Arquivo compactado inválido." });
    }

    ms.Position = 0;
    var dto = await _servico.SalvarArquivoAsync(ms, nome);
    try { await _auditoria.RegistrarAsync(User?.Identity?.Name ?? "anonimo", "UPLOAD_DOCUMENTO", $"DocumentoId={dto.Id};Nome={dto.NomeOriginal}", HttpContext.Connection.RemoteIpAddress?.ToString()); } catch { }
    return Ok(dto);
  }

  [HttpPost("{documentoId}/executar")]
  public async Task<IActionResult> Executar(int documentoId, int? tipoDocumentoId = null, int? dicionarioId = null)
  {
    await _servico.ExecutarRevisaoAsync(documentoId, tipoDocumentoId, dicionarioId);
    try { await _auditoria.RegistrarAsync(User?.Identity?.Name ?? "anonimo", "EXECUTAR_REVISAO", $"DocumentoId={documentoId};DicionarioId={dicionarioId}", HttpContext.Connection.RemoteIpAddress?.ToString()); } catch { }
    return Ok();
  }

  [HttpGet("{documentoId}/alteracoes")]
  public async Task<IActionResult> ListarAlteracoes(int documentoId, string? estado = null, double? confiancaMin = null, int pagina = 1, int tamanho = 20)
  {
    var (items, total) = await _servico.ListarAlteracoesAsync(documentoId, estado, confiancaMin, pagina, tamanho);
    return Ok(new { total, items = items.Select(i => AutoRevisor.Aplicacao.Mapeadores.AlteracaoMapeador.ParaDto(i)) });
  }

  [HttpPost("{documentoId}/alteracoes/{alteracaoId}/aprovar")]
  public async Task<IActionResult> Aprovar(int documentoId, int alteracaoId)
  {
    await _servico.AprovarAlteracaoAsync(documentoId, alteracaoId);
    try { await _auditoria.RegistrarAsync(User?.Identity?.Name ?? "anonimo", "APROVAR_ALTERACAO", $"DocumentoId={documentoId};AlteracaoId={alteracaoId}", HttpContext.Connection.RemoteIpAddress?.ToString()); } catch { }
    return Ok();
  }

  [HttpPost("{documentoId}/alteracoes/{alteracaoId}/reprovar")]
  public async Task<IActionResult> Reprovar(int documentoId, int alteracaoId)
  {
    await _servico.ReprovarAlteracaoAsync(documentoId, alteracaoId);
    try { await _auditoria.RegistrarAsync(User?.Identity?.Name ?? "anonimo", "REPROVAR_ALTERACAO", $"DocumentoId={documentoId};AlteracaoId={alteracaoId}", HttpContext.Connection.RemoteIpAddress?.ToString()); } catch { }
    return Ok();
  }

  [HttpPost("{documentoId}/exportar")]
  public async Task<IActionResult> Exportar(int documentoId)
  {
    // buscar documento
    var db = _servico; // usar servico para buscar documento via contexto interno
    // implementação direta: acessar contexto via reflection não é ideal; chamar o serviço para exportar
    // Para simplicidade, vamos assumir que RevisorAplicacaoServico expõe método para recuperar caminho e alterações aprovadas.
    try
    {
      await _auditoria.RegistrarAsync(User?.Identity?.Name ?? "anonimo", "EXPORTAR_DOCUMENTO", $"DocumentoId={documentoId}", HttpContext.Connection.RemoteIpAddress?.ToString());
    }
    catch { }

    var (bytes, nomeArquivo) = await _servico.GerarDocumentoRevisadoAsync(documentoId);
    if (bytes == null || bytes.Length == 0) return NotFound();

    return File(bytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", nomeArquivo);
  }
}
