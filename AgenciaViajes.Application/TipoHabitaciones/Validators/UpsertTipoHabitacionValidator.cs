using AgenciaViajes.Domain.Dtos.TipoHabitacion;
using FluentValidation;

namespace AgenciaViajes.Application.TipoHabitaciones.Validators
{
    public class UpsertTipoHabitacionValidator : AbstractValidator<UpsertTipoHabitacionDto>
    {
        public UpsertTipoHabitacionValidator()
        {
            RuleFor(q => q.Nombre)
            .NotEmpty()
            .WithMessage("{PropertyName} es requerido")
            .MaximumLength(50)
            .WithMessage("{PropertyName} no puede exceder los 50 caracteres");

            RuleFor(p => p.PrecioNoche)
            .GreaterThan(0.0m)
            .WithMessage("{PropertyName} debe ser mayor que 0.0")
            .PrecisionScale(10, 2, false)
            .WithMessage("{PropertyName} no puede tener más de 10 dígitos en total");

            RuleFor(q => q.Capacidad)
            .GreaterThan(0)
            .WithMessage("{PropertyName} debe ser mayor que 0");
        }
    }
}
