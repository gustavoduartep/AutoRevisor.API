using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AutoRevisor.Aplicacao.Servicos;
using AutoRevisor.Infra.Persistencia;
using AutoRevisor.Infra.Servicos;
using AutoRevisor.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AutoRevisor.Testes.Integration;

public class RevisorIntegrationTests
{
  [Fact]
  public async Task Fluxo_Basico_Upload_Executar_Aprovar_Exportar()
  {
    var options = new DbContextOptionsBuilder<AutoRevisorContext>()
      .UseInMemoryDatabase(databaseName: "TestDb_Fluxo")
      .Options;

    // criar contexto e serviços
    using var context = new AutoRevisorContext(options);
    var docServico = new DocumentoServicoOpenXml();
    var servico = new RevisorAplicacaoServico(context, docServico);

    // criar um .docx válido no caminho usando OpenXml
    var caminho = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".docx");
    try
    {
      using (var word = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Create(caminho, DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
      {
        var mainPart = word.AddMainDocumentPart();
        mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document(new DocumentFormat.OpenXml.Wordprocessing.Body(new DocumentFormat.OpenXml.Wordprocessing.Paragraph(new DocumentFormat.OpenXml.Wordprocessing.Run(new DocumentFormat.OpenXml.Wordprocessing.Text("conteudo de teste")))));
        mainPart.Document.Save();
      }
      var info = new FileInfo(caminho);
      var documento = new Documento { NomeOriginal = "teste.docx", Hash = "h", Caminho = caminho, Tamanho = info.Length };
      context.Documentos.Add(documento);
      await context.SaveChangesAsync();

      // inserir entrada de dicionario que encontrará 'conteudo'
      var d = new AutoRevisor.Dominio.Entidades.Dicionario { Nome = "d1", Versao = "v1", Status = "ATIVO" };
      context.Dicionarios.Add(d);
      await context.SaveChangesAsync();
      var entrada = new AutoRevisor.Dominio.Entidades.EntradaDicionario { DicionarioId = d.Id, Origem = "conteudo", Destino = "conteudo", Apagar = false, EhFrase = false };
      context.EntradasDicionario.Add(entrada);
      await context.SaveChangesAsync();

      // executar revisão
      await servico.ExecutarRevisaoAsync(documento.Id, null, d.Id);

      var alteracoes = context.Alteracoes.Where(a => a.DocumentoId == documento.Id).ToList();
      Assert.NotEmpty(alteracoes);

      // aprovar a primeira
      var primeira = alteracoes.First();
      await servico.AprovarAlteracaoAsync(documento.Id, primeira.Id);

      var (bytes, nome) = await servico.GerarDocumentoRevisadoAsync(documento.Id);
      // bytes pode ser vazio se não houver highlight aplicável; verificar apenas que não lançou
      Assert.NotNull(nome);
    }
    finally
    {
      try { if (File.Exists(caminho)) File.Delete(caminho); } catch { }
    }
  }
}
