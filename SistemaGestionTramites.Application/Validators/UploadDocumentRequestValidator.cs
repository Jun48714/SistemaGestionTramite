using FluentValidation;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Validators;

public class UploadDocumentRequestValidator : AbstractValidator<UploadDocumentRequest>
{
    public UploadDocumentRequestValidator()
    {
        RuleFor(x => x.DocumentTypeId)
            .NotEmpty().WithMessage("El tipo de documento es requerido");

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Las notas no pueden exceder 1000 caracteres");
    }
}

