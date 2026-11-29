using AgenciaViajes.Domain.Dtos.DetalleReserva;
using AgenciaViajes.Domain.Dtos.Reserva;
using AgenciaViajes.Domain.Entities;
using AgenciaViajes.Domain.Enums;
using AgenciaViajes.Domain.Repositories;
using AgenciaViajes.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AgenciaViajes.Infrastructure.Repositories
{
    public class ReservaRepository(AppDbContext dbContext) : IReservaRepository
    {
        public async Task<List<ReservacionesDto>> ObtenerReservasPorIdInvitadoAsync(Guid id)
        {
            var reservacionesRaw = await dbContext.Reservas.AsNoTracking()
                .GroupJoin(
                    dbContext.DetalleReservas,
                    reserva => reserva.Id,
                    detalleReserva => detalleReserva.IdReserva,
                    (reserva, detalleReserva) => new
                    {
                        Reserva = reserva,
                        DetalleReserva = detalleReserva.ToList()
                    }
                )
                .Join(
                    dbContext.CorrelativoReservas,
                    reserva => reserva.Reserva.Id,
                    contadorCorrelativo => contadorCorrelativo.IdReserva,
                    (combined, contadorCorrelativoReserva) => new
                    {
                        combined.Reserva,
                        combined.DetalleReserva,
                        ContadorCorrelativoReserva = contadorCorrelativoReserva
                    }
                )
                .Join(
                    dbContext.Habitaciones,
                    reserva => reserva.Reserva.IdHabitacion,
                    habitacion => habitacion.Id,
                    (combined, habitacion) => new
                    {
                        combined.Reserva,
                        combined.DetalleReserva,
                        combined.ContadorCorrelativoReserva,
                        Habitacion = habitacion
                    }
                )
                .Join(
                    dbContext.Hoteles,
                    combined => combined.Habitacion.IdHotel,
                    hotel => hotel.Id,
                    (combined, hotel) => new
                    {
                        combined.Reserva,
                        combined.DetalleReserva,
                        combined.ContadorCorrelativoReserva,
                        combined.Habitacion,
                        Hotel = hotel
                    }
                )
                .Join(
                    dbContext.Invitados,
                    combined => combined.Reserva.IdInvitado,
                    invitado => invitado.Id,
                    (combined, invitado) => new
                    {
                        combined.Reserva,
                        combined.DetalleReserva,
                        combined.ContadorCorrelativoReserva,
                        combined.Habitacion,
                        combined.Hotel,
                        Invitado = invitado
                    }
                )
                .Where(x => x.Reserva.IdInvitado == id && x.Reserva.Estado == EstadoReserva.Confirmada)
                .ToListAsync();

            return reservacionesRaw.Select(x => new ReservacionesDto
            {
                CodigoCorrelativo = x.ContadorCorrelativoReserva.Prefijo.ToString()
                + x.ContadorCorrelativoReserva.Periodo.ToString() +
                x.ContadorCorrelativoReserva.ValorActual.ToString().PadLeft(4, '0'),
                FechaIngreso = DateOnly.FromDateTime(x.Reserva.FechaIngreso),
                FechaSalida = DateOnly.FromDateTime(x.Reserva.FechaSalida),
                Hotel = x.Hotel.Nombre,
                NombreCliente = x.Invitado.Nombres + " " + x.Invitado.Apellidos,
                FechaReserva = DateOnly.FromDateTime(x.Reserva.FechaReserva),
                Estado = x.Reserva.Estado.ToString(),
                Subtotal = x.Reserva.Subtotal,
                Total = x.Reserva.Total.Cantidad,
                DetalleReserva = x.DetalleReserva.Select(x => new DetalleReservaDto
                {
                    Concepto = x.Concepto,
                    Cantidad = x.Cantidad,
                    PrecioUnitario = x.PrecioUnitario,
                    Importe = x.Importe
                })
                .ToList()
            })
            .ToList();
        }

        public void Crear(Reserva reserva)
        {
            dbContext.Reservas.Add(reserva);
        }
    }
}
