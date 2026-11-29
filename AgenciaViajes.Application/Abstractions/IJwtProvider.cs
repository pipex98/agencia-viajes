using AgenciaViajes.Domain.ValueObjects;

namespace AgenciaViajes.Application.Abstractions
{
    public interface IJwtProvider
    {
        Task<string> Create(Guid id, Email correoElectronico);
    }
}
