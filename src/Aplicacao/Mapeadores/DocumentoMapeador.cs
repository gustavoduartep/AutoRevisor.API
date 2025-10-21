using AutoRevisor.Dominio.Entidades;
using AutoRevisor.Aplicacao.Dtos;

namespace AutoRevisor.Aplicacao.Mapeadores;

public static class DocumentoMapeador
{
  public static DocumentoDto ParaDto(Documento entidade)
  {
    return new DocumentoDto
    {
      Id = entidade.Id,
      NomeOriginal = entidade.NomeOriginal,
      Hash = entidade.Hash,
      Tamanho = entidade.Tamanho
    };
  }

  public static Documento ParaEntidade(DocumentoDto dto)
  {
    return new Documento
    {
      Id = dto.Id,
      NomeOriginal = dto.NomeOriginal,
      Hash = dto.Hash,
      Tamanho = dto.Tamanho,
      Caminho = string.Empty
    };
  }
}
