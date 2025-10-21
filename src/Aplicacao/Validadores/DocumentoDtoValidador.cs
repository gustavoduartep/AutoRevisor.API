using FluentValidation;
using AutoRevisor.Aplicacao.Dtos;

namespace AutoRevisor.Aplicacao.Validadores;

public class DocumentoDtoValidador : AbstractValidator<DocumentoDto>
{
  public DocumentoDtoValidador()
  {
    RuleFor(x => x.NomeOriginal).NotEmpty();
    RuleFor(x => x.Hash).NotEmpty();
    RuleFor(x => x.Tamanho).GreaterThan(0);
  }
}
