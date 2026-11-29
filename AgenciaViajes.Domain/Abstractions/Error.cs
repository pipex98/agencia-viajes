using AgenciaViajes.Domain.Enums;

namespace AgenciaViajes.Domain.Abstractions
{
    public sealed record Error(string Code, string Description, TipoError TipoError)
    {
        public static Error NotFound(string code, string description) => new(code, description, TipoError.NotFound);

        public static Error Validation(string code, string description) => new(code, description, TipoError.Validation);

        public static Error Conflict(string code, string description) => new(code, description, TipoError.Conflict);

        public static Error Failure(string code, string description) => new(code, description, TipoError.Failure);

    }
}
