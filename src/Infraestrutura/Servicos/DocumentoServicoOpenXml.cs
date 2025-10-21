using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace AutoRevisor.Infra.Servicos;

public interface IDocumentoServicoOpenXml
{
  string ExtrairTexto(string caminho);
  byte[] ExportarComHighlights(string caminhoOrigem, IEnumerable<(int inicio, int fim, string texto)> alteracoes, string nomeSaida);
}

public class DocumentoServicoOpenXml : IDocumentoServicoOpenXml
{
  public string ExtrairTexto(string caminho)
  {
    using var doc = WordprocessingDocument.Open(caminho, false);
    var body = doc.MainDocumentPart?.Document.Body;
    return body?.InnerText ?? string.Empty;
  }

  public byte[] ExportarComHighlights(string caminhoOrigem, IEnumerable<(int inicio, int fim, string texto)> alteracoes, string nomeSaida)
  {
    // Normalizar e mesclar ranges (inicio,fim) para evitar sobreposições
    var ranges = alteracoes.Select(a => (inicio: a.inicio, fim: a.fim))
                           .Where(r => r.fim > r.inicio)
                           .OrderBy(r => r.inicio)
                           .ToList();

    var merged = new List<(int inicio, int fim)>();
    foreach (var r in ranges)
    {
      if (!merged.Any()) { merged.Add(r); continue; }
      var ultimo = merged.Last();
      if (r.inicio <= ultimo.fim)
      {
        // overlap
        merged[merged.Count - 1] = (ultimo.inicio, Math.Max(ultimo.fim, r.fim));
      }
      else merged.Add(r);
    }

    using var ms = new MemoryStream();
    using var origem = WordprocessingDocument.Open(caminhoOrigem, false);
    origem.Clone(ms);
    ms.Position = 0;
    using var doc = WordprocessingDocument.Open(ms, true);
    var body = doc.MainDocumentPart!.Document.Body;

    // Iterar pelos <w:r> existentes, mantendo offset global
    int offsetGlobal = 0;
    var runs = body.Descendants<Run>().ToList(); // materializa lista para evitar edição durante iteração
    foreach (var run in runs)
    {
      // concatenar texto dos Text dentro do run
      var textos = run.Descendants<Text>().ToList();
      if (!textos.Any()) { continue; }
      var fullText = string.Concat(textos.Select(t => t.Text ?? string.Empty));
      var comprimento = fullText.Length;

      if (comprimento == 0)
      {
        offsetGlobal += 0;
        continue;
      }

      // determinar pontos de corte locais a partir dos merged ranges que intersectam este run
      var cortes = new SortedSet<int>();
      cortes.Add(0);
      cortes.Add(comprimento);
      foreach (var r in merged)
      {
        if (r.fim <= offsetGlobal) continue;
        if (r.inicio >= offsetGlobal + comprimento) continue;
        var localInicio = Math.Max(0, r.inicio - offsetGlobal);
        var localFim = Math.Min(comprimento, r.fim - offsetGlobal);
        cortes.Add(localInicio);
        cortes.Add(localFim);
      }

      if (cortes.Count <= 2)
      {
        // nenhuma interseção: apenas manter o run original
        offsetGlobal += comprimento;
        continue;
      }

      // criar novos runs por segmento
      var novosRuns = new List<Run>();
      var cortesArray = cortes.ToArray();
      for (int i = 0; i < cortesArray.Length - 1; i++)
      {
        var inicioLocal = cortesArray[i];
        var fimLocal = cortesArray[i + 1];
        if (fimLocal <= inicioLocal) continue;
        var segmento = fullText.Substring(inicioLocal, fimLocal - inicioLocal);

        // verificar se este segmento está coberto por algum merged range
        var segmentoCoberto = merged.Any(r => r.inicio < offsetGlobal + fimLocal && r.fim > offsetGlobal + inicioLocal);

        // clonar propriedades do run original (sem os filhos Text)
        RunProperties? rp = null;
        if (run.RunProperties != null) rp = (RunProperties)run.RunProperties.CloneNode(true);

        if (segmentoCoberto)
        {
          rp ??= new RunProperties();
          rp.Highlight = new Highlight { Val = HighlightColorValues.Yellow };
        }

        var novoRun = new Run();
        if (rp != null) novoRun.RunProperties = (RunProperties)rp.CloneNode(true);
        var novoText = new Text(segmento);
        novoRun.AppendChild(novoText);
        novosRuns.Add(novoRun);
      }

      // inserir novos runs antes do run original e remover o original
      foreach (var nr in novosRuns) run.Parent!.InsertBefore(nr, run);
      run.Remove();

      offsetGlobal += comprimento;
    }

    doc.MainDocumentPart!.Document.Save();
    return ms.ToArray();
  }
}
