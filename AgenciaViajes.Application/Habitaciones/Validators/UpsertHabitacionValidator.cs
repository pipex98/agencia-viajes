using AgenciaViajes.Domain.Dtos.Habitacion;
using FluentValidation;

namespace AgenciaViajes.Application.Habitaciones.Validators
{
    public class UpsertHabitacionValidator : AbstractValidator<UpsertHabitacionDto>
    {
        public UpsertHabitacionValidator()
        {
            RuleFor(q => q.IdHotel)
            .NotEmpty()
            .WithMessage("{PropertyName} es requerido");

            RuleFor(q => q.IdTipoHabitacion)
            .NotEmpty()
            .WithMessage("{PropertyName} es requerido");
        }
    }
}
