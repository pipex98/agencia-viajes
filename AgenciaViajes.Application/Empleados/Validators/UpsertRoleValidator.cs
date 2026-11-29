using AgenciaViajes.Domain.Dtos.Role;
using FluentValidation;

namespace AgenciaViajes.Application.Empleados.Validators
{
    public class UpsertRoleValidator : AbstractValidator<UpsertRoleDto>
    {
        public UpsertRoleValidator()
        {
            RuleFor(q => q.Id)
            .NotEmpty()
            .WithMessage("{PropertyName} es requerido");
        }
    }
}
