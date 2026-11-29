using AgenciaViajes.Application.Abstractions;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Infrastructure.Authentication;
using AgenciaViajes.Infrastructure.Data;
using AgenciaViajes.Infrastructure.Interceptors;
using AgenciaViajes.Infrastructure.Repositories;
using AgenciaViajes.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AgenciaViajes.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services, IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection")!;

            services.AddSingleton<ConvertDomainEventsToOutboxMessagesInterceptor>();

            services.AddDbContext<AppDbContext>(
            (sp, optionsBuilder) =>
            {
                var interceptor = sp.GetService<ConvertDomainEventsToOutboxMessagesInterceptor>();

                optionsBuilder.UseSqlServer(connectionString, sqlServerOptionsAction: 
                sqlOptions =>
                {
                     sqlOptions.EnableRetryOnFailure(
                         maxRetryCount: 10,
                         maxRetryDelay: TimeSpan.FromSeconds(30),
                         errorNumbersToAdd: null
                     );
                }
            )
            .AddInterceptors(interceptor!);
            });

            services.AddScoped<IHotelRepository, HotelRepository>();
            services.AddScoped<IHabitacionRepository, HabitacionRepository>();
            services.AddScoped<IInvitadoRepository, InvitadoRepository>();
            services.AddScoped<ITipoHabitacionRepository, TipoHabitacionRepository>();
            services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();
            services.AddScoped<ITipoDocumentoRepository, TipoDocumentoRepository>();
            services.AddScoped<IGeneroRepository, GeneroRepository>();
            services.AddScoped<ICiudadRepository, CiudadRepository>();
            services.AddScoped<IReservaRepository, ReservaRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ICorrelativoReservaRepository, CorrelativoReservaRepository>();
            services.AddScoped<ICodigoEmpleadosRepository, CodigoEmpleadosRepository>();

            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IJwtProvider, JwtProvider>();
            services.AddScoped<IPasswordHasherService, PasswordHasherService>();

            return services;
        }
    }
}
