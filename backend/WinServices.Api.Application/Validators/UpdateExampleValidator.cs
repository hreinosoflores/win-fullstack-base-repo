using FluentValidation;
using WinServices.Api.Application.DTOs;

namespace WinServices.Api.Application.Validators;

public sealed class UpdateExampleValidator : AbstractValidator<UpdateExampleRequest>
{
    public UpdateExampleValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres.");

        RuleFor(x => x.Categoria)
            .MaximumLength(500).WithMessage("La categoría no puede superar los 500 caracteres.")
            .When(x => x.Categoria is not null);
    }
}
