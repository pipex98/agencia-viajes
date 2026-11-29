using AgenciaViajes.Domain.Dtos.Invitado;
using FluentValidation;

namespace AgenciaViajes.Application.Invitados.Validators
{
    public class AddInvitadoValidator : AbstractValidator<AddInvitadoDto>
    {
        public AddInvitadoValidator()
        {
            RuleFor(q => q.IdTipoDocumento)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido");

            RuleFor(q => q.IdGenero)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido");

            RuleFor(q => q.Nombres)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido")
                .MaximumLength(100)
                .WithMessage("{PropertyName} no puede exceder los 100 caracteres");

            RuleFor(q => q.Apellidos)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido")
                .MaximumLength(100)
                .WithMessage("{PropertyName} no puede exceder los 100 caracteres");

            RuleFor(e => e.FechaNacimiento)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerida");

            RuleFor(q => q.CorreoElectronico)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido")
                .MaximumLength(150)
                .WithMessage("{PropertyName} no puede exceder los 150 caracteres");

            RuleFor(q => q.Contraseña)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido")
                .MaximumLength(255)
                .WithMessage("{PropertyName} no puede exceder los 255 caracteres");

            RuleFor(q => q.Telefono)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido")
                .MaximumLength(20)
                .WithMessage("{PropertyName} no puede exceder los 20 caracteres");
        }
    }
}
