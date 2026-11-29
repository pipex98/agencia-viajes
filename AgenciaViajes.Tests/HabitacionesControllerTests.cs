using AgenciaViajes.Domain.Dtos.DetalleReserva;
using AgenciaViajes.Domain.Dtos.Reserva;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace AgenciaViajes.API.Tests
{
    public class HabitacionesControllerTests : IClassFixture<AgenciaViajesApiFactory>
    {
        readonly HttpClient _client;

        public HabitacionesControllerTests(AgenciaViajesApiFactory factory)
        {
            _client = factory.CreateClient();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Utils.GetJwtToken());
        }

        [Fact]
        public async Task ReservarHabitacion()
        {
            var reserva = new AddReservaDto
            {
                IdInvitado = new Guid("0376eec9-3f21-4469-a653-3d38792d9ea7"),
                IdHabitacion = new Guid("5b27b457-2f97-4348-bbc9-cf7e1459006e"),
                FechaIngreso = new DateTime(2026, 7, 23, 17, 30, 00),
                FechaSalida = new DateTime(2026, 8, 15, 14, 00, 00),
                ContactoEmergencia = "Martha Jimenez 3234643253",
                DetalleReservas = new List<AddDetalleReservaDto>
                {
                    new AddDetalleReservaDto
                    {
                        Concepto = "Noches",
                        Cantidad = 7,
                        PrecioUnitario = 70000.00m
                    },
                    new AddDetalleReservaDto
                    {
                        Concepto = "Desayuno",
                        Cantidad = 7,
                        PrecioUnitario = 40000.00m
                    },
                    new AddDetalleReservaDto
                    {
                        Concepto = "Recogida en el aeropuerto",
                        Cantidad = 1,
                        PrecioUnitario = 100000.00m
                    }
                }
            };

            var response = await _client.PostAsJsonAsync(
              "/api/reservas/crear", 
              reserva, 
              TestContext.Current.CancellationToken
            );

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
