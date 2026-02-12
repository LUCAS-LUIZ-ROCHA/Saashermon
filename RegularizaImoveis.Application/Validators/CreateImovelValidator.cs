using FluentValidation;
using RegularizaImoveis.Api.Controllers;  // DTOs do controller

namespace RegularizaImoveis.Application.Validators;

public class CreateImovelValidator : AbstractValidator<CreateImovelDto>
{
    public CreateImovelValidator()
    {
        RuleFor(x => x.Matricula)
            .NotEmpty().WithMessage("Matrícula é obrigatória")
            .ExactLength(16).WithMessage("Matrícula deve ter exatamente 16 caracteres")
            .Matches(@"^[0-9]{16}$").WithMessage("Matrícula deve conter apenas 16 dígitos numéricos");

        RuleFor(x => x.Endereco)
            .NotEmpty().WithMessage("Endereço é obrigatório")
            .MinimumLength(5).WithMessage("Endereço deve ter no mínimo 5 caracteres")
            .MaximumLength(200).WithMessage("Endereço deve ter no máximo 200 caracteres");
    }
}
