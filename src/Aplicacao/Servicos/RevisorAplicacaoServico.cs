using AutoRevisor.Aplicacao.Dtos;
using AutoRevisor.Infra.Persistencia;
using AutoRevisor.Infra.Servicos;
using AutoRevisor.Dominio.Entidades;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace AutoRevisor.Aplicacao.Servicos;

public class RevisorAplicacaoServico
{
  private readonly AutoRevisorContext _context;
  private readonly IDocumentoServicoOpenXml _documentoServico;

  public RevisorAplicacaoServico(AutoRevisorContext context, IDocumentoServicoOpenXml documentoServico)
  {
    _context = context;
    _documentoServico = documentoServico;
  }

  public async Task<DocumentoDto> SalvarArquivoAsync(Stream stream, string nomeArquivo)
  {
    using var ms = new MemoryStream();
    await stream.CopyToAsync(ms);
    var bytes = ms.ToArray();
    var hash = Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(bytes));

    var caminho = Path.Combine(Path.GetTempPath(), hash + ".docx");
    await File.WriteAllBytesAsync(caminho, bytes);

    var entidade = new Documento
    {
      NomeOriginal = nomeArquivo,
      Hash = hash,
      Caminho = caminho,
      Tamanho = bytes.Length
    };

    _context.Documentos.Add(entidade);
    await _context.SaveChangesAsync();

    return AutoRevisor.Aplicacao.Mapeadores.DocumentoMapeador.ParaDto(entidade);
  }

  public async Task ExecutarRevisaoAsync(int documentoId, int? tipoDocumentoId, int? dicionarioId)
  {
    var doc = await _context.Documentos.FindAsync(documentoId);
    if (doc == null) throw new InvalidOperationException("Documento não encontrado");

    var texto = _documentoServico.ExtrairTexto(doc.Caminho);
    var entradas = _context.EntradasDicionario.AsQueryable();
    if (dicionarioId.HasValue) entradas = entradas.Where(e => e.DicionarioId == dicionarioId.Value);
    if (tipoDocumentoId.HasValue) entradas = entradas.Where(e => e.TipoDocumentoId == null || e.TipoDocumentoId == tipoDocumentoId.Value);

    var lista = await entradas.ToListAsync();
    foreach (var entrada in lista)
    {
      var pattern = entrada.EhFrase ? Regex.Escape(entrada.Origem) : $"\\b{Regex.Escape(entrada.Origem)}\\b";
      var matches = Regex.Matches(texto, pattern, RegexOptions.IgnoreCase);
      foreach (Match m in matches)
      {
        var alteracao = new Alteracao
        {
          DocumentoId = doc.Id,
          EntradaDicionarioId = entrada.Id,
          OrigemEncontrada = entrada.Origem,
          DestinoSugerido = entrada.Destino,
          Confianca = entrada.Apagar ? 0.99 : 0.9,
          Estado = "PENDENTE",
          OffsetInicio = m.Index,
          OffsetFim = m.Index + m.Length
        };
        _context.Alteracoes.Add(alteracao);
      }
    }

    await _context.SaveChangesAsync();
  }

  public async Task<(byte[] Bytes, string NomeArquivo)> GerarDocumentoRevisadoAsync(int documentoId)
  {
    var doc = await _context.Documentos.FindAsync(documentoId);
    if (doc == null) throw new InvalidOperationException("Documento não encontrado");

    var aprovadas = await _context.Alteracoes.Where(a => a.DocumentoId == documentoId && a.Estado == "APROVADA").ToListAsync();
    var ranges = aprovadas.Select(a => (a.OffsetInicio, a.OffsetFim, a.OrigemEncontrada ?? string.Empty));

    // sanitizar nome do arquivo: remover caracteres inválidos e truncar
    var baseNome = Path.GetFileNameWithoutExtension(doc.NomeOriginal) ?? "documento";
    var invalid = Path.GetInvalidFileNameChars();
    var safe = new string(baseNome.Where(c => !invalid.Contains(c)).ToArray());
    if (string.IsNullOrWhiteSpace(safe)) safe = "documento";
    // limitar comprimento do nome para evitar problemas
    if (safe.Length > 64) safe = safe.Substring(0, 64);
    var nomeSaida = safe + doc.Hash + "-revisado.docx";
    var bytes = _documentoServico.ExportarComHighlights(doc.Caminho, ranges, nomeSaida);
    return (bytes, nomeSaida);
  }

  public async Task<(IEnumerable<Alteracao>, int total)> ListarAlteracoesAsync(int documentoId, string? estado = null, double? confiancaMin = null, int pagina = 1, int tamanho = 20)
  {
    var query = _context.Alteracoes.Where(a => a.DocumentoId == documentoId).AsQueryable();
    if (!string.IsNullOrEmpty(estado)) query = query.Where(a => a.Estado == estado);
    if (confiancaMin.HasValue) query = query.Where(a => a.Confianca >= confiancaMin.Value);
    var total = await query.CountAsync();
    var items = await query.Skip((pagina - 1) * tamanho).Take(tamanho).ToListAsync();
    return (items, total);
  }

  public async Task AprovarAlteracaoAsync(int documentoId, int alteracaoId)
  {
    var a = await _context.Alteracoes.FindAsync(alteracaoId);
    if (a == null || a.DocumentoId != documentoId) throw new InvalidOperationException("Alteracao não encontrada");
    a.Estado = "APROVADA";
    await _context.SaveChangesAsync();
  }

  public async Task ReprovarAlteracaoAsync(int documentoId, int alteracaoId)
  {
    var a = await _context.Alteracoes.FindAsync(alteracaoId);
    if (a == null || a.DocumentoId != documentoId) throw new InvalidOperationException("Alteracao não encontrada");
    a.Estado = "REPROVADA";
    await _context.SaveChangesAsync();
  }
}
