using FluentValidation;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Domain.Constants;

namespace SistemaGestionTramites.Application.Validators;

public class PerformActionRequestValidator : AbstractValidator<PerformActionRequest>
{
    public PerformActionRequestValidator()
    {
        RuleFor(x => x.ActionCode)
            .NotEmpty().WithMessage("El código de acción es requerido")
            .Must(BeValidActionCode).WithMessage("El código de acción no es válido");

        RuleFor(x => x.Notes)
            .MaximumLength(5000).WithMessage("Las notas no pueden exceder 5000 caracteres");

        RuleFor(x => x.PublicNotes)
            .MaximumLength(800).WithMessage("Las notas públicas no pueden exceder 800 caracteres");
    }

    private bool BeValidActionCode(string actionCode)
    {
        return actionCode == ActionCodes.APROBAR ||
               actionCode == ActionCodes.RECHAZAR ||
               actionCode == ActionCodes.SUBSANAR ||
               actionCode == ActionCodes.DERIVAR ||
               actionCode == ActionCodes.FINALIZAR;
    }
}

