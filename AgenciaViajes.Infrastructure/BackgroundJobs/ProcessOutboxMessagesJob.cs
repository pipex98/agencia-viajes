using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Primitives;
using AgenciaViajes.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Quartz;

namespace AgenciaViajes.Infrastructure.BackgroundJobs
{
    [DisallowConcurrentExecution]
    public class ProcessOutboxMessagesJob : IJob
    {
        private readonly AppDbContext _dbContext;

        private readonly IPublisher _publisher;

        public ProcessOutboxMessagesJob(AppDbContext dbContext, IPublisher publisher)
        {
            _dbContext = dbContext;
            _publisher = publisher;
        }

        public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
        {
            List<MensajeBandejaSalida> messages = await _dbContext
                .Set<MensajeBandejaSalida>()
                .Where(m => m.ProcesadoEnUtc == null)
                .Take(20)
                .ToListAsync(cancellationToken);

            foreach (MensajeBandejaSalida outboxMessage in messages)
            {
                IDomainEvent? domainEvent = JsonConvert
                    .DeserializeObject<IDomainEvent>(outboxMessage.Contenido);

                if (domainEvent is null)
                {
                    continue;
                }

                await _publisher.Publish(domainEvent, cancellationToken);

                outboxMessage.ProcesadoEnUtc = DateTime.UtcNow;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
