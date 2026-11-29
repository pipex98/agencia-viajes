using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Primitives;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Newtonsoft.Json;

namespace AgenciaViajes.Infrastructure.Interceptors
{
    public sealed class ConvertDomainEventsToOutboxMessagesInterceptor
        : SaveChangesInterceptor
    {
        public override ValueTask<int> SavedChangesAsync(
            SaveChangesCompletedEventData eventData, int result, 
            CancellationToken cancellationToken = default)
        {
            DbContext? dbContext = eventData.Context;

            if (dbContext is null)
            {
                return base.SavedChangesAsync(eventData, result, cancellationToken);
            }

            var mensajesBandejaSalida = dbContext.ChangeTracker
                .Entries<AggregateRoot>()
                .Select(x => x.Entity)
                .SelectMany(aggregateRoot =>
                {
                    var domainEvents = aggregateRoot.GetDomainEvents();

                    aggregateRoot.ClearDomainEvents();

                    return domainEvents;
                })
                .Select(domainEvent => new MensajeBandejaSalida
                {
                    OcurrioEnUtc = DateTime.UtcNow,
                    Tipo = domainEvent.GetType().Name,
                    Contenido = JsonConvert.SerializeObject(
                        domainEvent,
                        new JsonSerializerSettings
                        {
                            TypeNameHandling = TypeNameHandling.All,
                        }
                    ),
                })
                .ToList();

            dbContext.Set<MensajeBandejaSalida>().AddRange(mensajesBandejaSalida);

            return base.SavedChangesAsync(eventData, result, cancellationToken);
        }

    }
}
