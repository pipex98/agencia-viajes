using AgenciaViajes.Domain.Dtos.Empleado;
using FluentValidation;

namespace AgenciaViajes.Application.Empleados.Validators
{
    public class LoginEmpleadoValidator : AbstractValidator<LoginEmpleadoDto>
    {
        public LoginEmpleadoValidator()
        {
            RuleFor(q => q.CodigoEmpleado)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido")
                .MaximumLength(11)
                .WithMessage("{PropertyName} no puede exceder los 11 caracteres");

            RuleFor(q => q.Contraseña)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido")
                .MaximumLength(255)
                .WithMessage("{PropertyName} no puede exceder los 255 caracteres");
        }
    }
}
