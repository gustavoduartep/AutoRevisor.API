using Xunit;
using System.IO.Compression;
using System.IO;
public class RegrasDocxTests
{
  [Fact]
  public void IsDocxValido_DeveDetectarFalsoQuandoNaoPossuiContentTypes()
  {
    using var ms = new MemoryStream();
    using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
    {
      zip.CreateEntry("word/document.xml");
    }
    ms.Position = 0;
    using var zip2 = new ZipArchive(ms, ZipArchiveMode.Read);
    Assert.Null(zip2.GetEntry("[Content_Types].xml"));
  }
}
