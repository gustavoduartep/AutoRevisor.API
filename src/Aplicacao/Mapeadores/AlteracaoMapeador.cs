using AutoRevisor.Aplicacao.Dtos;
using AutoRevisor.Dominio.Entidades;

namespace AutoRevisor.Aplicacao.Mapeadores;

public static class AlteracaoMapeador
{
  public static AlteracaoDto ParaDto(Alteracao e) => new AlteracaoDto
  {
    Id = e.Id,
    DocumentoId = e.DocumentoId,
    OrigemEncontrada = e.OrigemEncontrada,
    DestinoSugerido = e.DestinoSugerido,
    Confianca = e.Confianca,
    Estado = e.Estado
  };
}
