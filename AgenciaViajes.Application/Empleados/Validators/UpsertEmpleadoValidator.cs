using AgenciaViajes.Domain.Dtos.Personal;
using FluentValidation;

namespace AgenciaViajes.Application.Empleados.Validators
{
    public class UpsertEmpleadoValidator : AbstractValidator<UpsertEmpleadoDto>
    {
        public UpsertEmpleadoValidator()
        {
            var fechaFundacionAgencia = new DateOnly(2010, 07, 14);

            RuleFor(q => q.IdHotel)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido");

            RuleFor(q => q.Nombres)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido");

            RuleFor(q => q.Apellidos)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido");

            RuleFor(q => q.Salario)
                .GreaterThan(0.0m)
                .WithMessage("{PropertyName} debe ser mayor que 0.0")
                .PrecisionScale(10, 2, false)
                .WithMessage("{PropertyName} no puede tener más de 10 dígitos en total");

            RuleFor(x => x.FechaNacimiento)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerida.")
                .LessThan(DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("{PropertyName} debe ser en el pasado")
                .GreaterThanOrEqualTo(new DateOnly(1900, 1, 1))
                .WithMessage("{PropertyName} no es válida.");

            RuleFor(q => q.Telefono)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido");

            RuleFor(x => x.FechaContratacion)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerida")
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("La fecha de contratación no puede ser una fecha futura")
                .GreaterThanOrEqualTo(fechaFundacionAgencia)
                .WithMessage($"FechaContratación no puede ser anterior a la fundación de la agencia ({fechaFundacionAgencia:dd/MM/yyyy})");

            RuleFor(x => x.CorreoElectronico)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido");

            RuleFor(x => x.Contraseña)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerida");
        }
    }
}
