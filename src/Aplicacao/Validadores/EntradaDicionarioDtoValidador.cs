using FluentValidation;
using AutoRevisor.Aplicacao.Dtos;

namespace AutoRevisor.Aplicacao.Validadores;

public class EntradaDicionarioDtoValidador : AbstractValidator<EntradaDicionarioDto>
{
  public EntradaDicionarioDtoValidador()
  {
    RuleFor(x => x.Origem).NotEmpty();
    When(x => x.Apagar, () =>
    {
      RuleFor(x => x.Destino).Null();
    });
  }
}
