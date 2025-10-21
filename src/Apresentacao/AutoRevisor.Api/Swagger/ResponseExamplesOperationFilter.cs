using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace AutoRevisor.Api.Swagger;

public class ResponseExamplesOperationFilter : IOperationFilter
{
  public void Apply(OpenApiOperation operation, OperationFilterContext context)
  {
    if (operation == null) return;

    // adicionar exemplo 415 para endpoints que aceitam upload (rota contém 'upload')
    var hasUpload = context.MethodInfo.Name.Contains("Upload", System.StringComparison.OrdinalIgnoreCase) ||
                    context.ApiDescription.RelativePath?.Contains("upload") == true;

    if (hasUpload)
    {
      var example415 = new OpenApiObject
      {
        ["codigo"] = new OpenApiString("FORMATO_NAO_SUPORTADO"),
        ["mensagem"] = new OpenApiString("O formato .doc não é suportado. Abra no Word e use 'Salvar como' .docx antes de enviar.")
      };

      var response415 = new OpenApiResponse { Description = "Formato não suportado" };
      response415.Content.Add("application/json", new OpenApiMediaType { Example = example415 });
      operation.Responses["415"] = response415;

      // exemplo 200 para upload -> DocumentoDto
      var exemplo200 = new OpenApiObject
      {
        ["id"] = new OpenApiInteger(1),
        ["nomeOriginal"] = new OpenApiString("contrato.docx"),
        ["hash"] = new OpenApiString("abc123"),
        ["tamanho"] = new OpenApiInteger(12345)
      };
      var response200 = new OpenApiResponse { Description = "Documento salvo" };
      response200.Content.Add("application/json", new OpenApiMediaType { Example = exemplo200 });
      operation.Responses["200"] = response200;
    }

    // para export endpoints (contendo 'exportar'), adicionar exemplo de sucesso (arquivo) e 404
    var hasExport = context.MethodInfo.Name.Contains("Exportar", System.StringComparison.OrdinalIgnoreCase) ||
                    context.ApiDescription.RelativePath?.Contains("exportar") == true;
    if (hasExport)
    {
      var response200File = new OpenApiResponse { Description = "Arquivo .docx gerado" };
      // Content type application/vnd.openxmlformats-officedocument.wordprocessingml.document
      response200File.Content.Add("application/vnd.openxmlformats-officedocument.wordprocessingml.document", new OpenApiMediaType());
      operation.Responses["200"] = response200File;

      var response404 = new OpenApiResponse { Description = "Documento não encontrado" };
      operation.Responses["404"] = response404;
    }
  }
}
