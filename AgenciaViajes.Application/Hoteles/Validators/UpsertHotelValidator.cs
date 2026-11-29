using AgenciaViajes.Domain.Dtos.Hotel;
using FluentValidation;

namespace AgenciaViajes.Application.Hoteles.Validators
{
    public class UpsertHotelValidator : AbstractValidator<UpsertHotelDto>
    {
        public UpsertHotelValidator()
        {
            RuleFor(q => q.IdEmpleado)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido");

            RuleFor(q => q.IdCiudad)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido");

            RuleFor(q => q.Nombre)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido")
                .MaximumLength(150)
                .WithMessage("{PropertyName} no puede exceder los 150 caracteres");

            RuleFor(q => q.Direccion)
                .NotEmpty()
                .WithMessage("{PropertyName} es requerido")
                .MaximumLength(255)
                .WithMessage("{PropertyName} no puede exceder los 255 caracteres");

        }
    }
}
