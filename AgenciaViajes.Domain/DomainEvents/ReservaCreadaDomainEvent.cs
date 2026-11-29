using AgenciaViajes.Domain.Primitives;

namespace AgenciaViajes.Domain.DomainEvents
{
    public sealed record ReservaCreadaDomainEvent(Guid IdHabitacion, Guid IdInvitado) 
    : IDomainEvent { }
}
