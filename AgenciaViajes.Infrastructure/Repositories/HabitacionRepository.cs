using AgenciaViajes.Domain.Dtos.Email;
using AgenciaViajes.Domain.Dtos.Habitacion;
using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Enums;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Domain.Utils;
using AgenciaViajes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgenciaViajes.Infrastructure.Repositories
{
    public class HabitacionRepository(AppDbContext dbContext) : IHabitacionRepository
    {
        public async Task<List<HabitacionesDto>> ObtenerHabitacionesDisponibles(ParametrosBusquedaHabitacionDto dto, int diasEstancia)
        {
            var habitacionesRaw = await dbContext.Habitaciones.AsNoTracking()
                .Join(
                    dbContext.Hoteles,
                    habitacion => habitacion.IdHotel,
                    hotel => hotel.Id,
                    (habitacion, hotel) => new { Habitacion = habitacion, Hotel = hotel }
                )
                .Join(
                    dbContext.Ciudades,
                    combined => combined.Hotel.IdCiudad,
                    ciudad => ciudad.Id,
                    (combined, ciudad) => new { combined.Habitacion, combined.Hotel, Ciudad = ciudad }
                )
                .Join(
                    dbContext.TipoHabitaciones,
                    combined => combined.Habitacion.Id,
                    tipoHabitacion => tipoHabitacion.Id,
                    (combined, tipoHabitacion) => new { combined.Habitacion, combined.Hotel, combined.Ciudad, TipoHabitacion = tipoHabitacion }
                )
                .Where(x => x.Ciudad.Nombre == dto.CiudadDestino
                         && x.Hotel.Estado == EstadoHotel.Habilitado
                         && x.Habitacion.Estado != EstadoHabitacion.Reservada
                         || x.Habitacion.Estado != EstadoHabitacion.Deshabilitada
                         && x.TipoHabitacion.Capacidad >= dto.Capacidad
                         && !dbContext.Reservas.Any(r => r.IdHabitacion == x.Habitacion.Id
                             && r.Estado != EstadoReserva.Cancelada
                             && dto.FechaIngreso < r.FechaSalida && dto.FechaSalida > r.FechaIngreso
                         ))
                .ToListAsync();

            return habitacionesRaw.Select(x => new HabitacionesDto
            {
                Ciudad = x.Ciudad.Nombre,
                Hotel = x.Hotel.Nombre,
                TipoHabitacion = x.TipoHabitacion.Nombre,
                Capacidad = x.TipoHabitacion.Capacidad,
                Subtotal = MathUtils.RedondearDecimal(diasEstancia * x.TipoHabitacion.PrecioNoche),
                Impuestos = MathUtils.RedondearDecimal((diasEstancia * x.TipoHabitacion.PrecioNoche) * 0.19m),
                Total = MathUtils.RedondearDecimal(diasEstancia * x.TipoHabitacion.PrecioNoche) +
                MathUtils.RedondearDecimal((diasEstancia * x.TipoHabitacion.PrecioNoche) * 0.19m)
            })
            .ToList();
        }

        public async Task<Habitacion?> ObtenerHabitacionPorIdAsync(Guid id)
        {
            return await dbContext.Habitaciones.FirstOrDefaultAsync(h => h.Id == id);
        }

        public async Task<DestinatarioDto?> ObtenerDatosAsesorPorIdHabitacionAsync(Guid id)
        {
            return await dbContext.Habitaciones.AsNoTracking()
                .Where(h => h.Id == id)
                .Select(h => new DestinatarioDto
                {
                    Nombre = h.Hotel.Empleados.Select(p => p.Nombres + " " + p.Apellidos).FirstOrDefault()!,
                    Email = h.Hotel.Empleados.Select(p => p.CorreoElectronico.Value).FirstOrDefault()!
                })
                .FirstOrDefaultAsync();
        }

        public void Crear(Habitacion habitacion)
        {
            dbContext.Habitaciones.Add(habitacion);
        }
    }
}
