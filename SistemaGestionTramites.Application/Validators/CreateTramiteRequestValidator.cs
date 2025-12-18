using FluentValidation;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Validators;

public class CreateTramiteRequestValidator : AbstractValidator<CreateTramiteRequest>
{
    public CreateTramiteRequestValidator()
    {
        RuleFor(x => x.TramiteTypeId)
            .NotEmpty().WithMessage("El tipo de trámite es requerido");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título es requerido")
            .MaximumLength(250).WithMessage("El título no puede exceder 250 caracteres");

        RuleFor(x => x.Description)
            .MaximumLength(5000).WithMessage("La descripción no puede exceder 5000 caracteres");

        RuleFor(x => x.Priority)
            .InclusiveBetween((byte)1, (byte)3).WithMessage("La prioridad debe estar entre 1 y 3");
    }
}

