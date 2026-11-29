using AgenciaViajes.Domain.Dtos.Invitado;
using FluentValidation;

namespace AgenciaViajes.Application.Invitados.Validators
{
    public class LoginInvitadoValidator : AbstractValidator<LoginInvitadoDto>
    {
        public LoginInvitadoValidator()
        {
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
        }
    }
}
