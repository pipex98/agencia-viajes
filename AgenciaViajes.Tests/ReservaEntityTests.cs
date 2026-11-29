using AgenciaViajes.Domain.Entities;
using Xunit;

namespace AgenciaViajes.API.Tests;

public sealed class ReservaEntityTests
{
    [Fact]
    public void CalcularPrecio()
    {
        var reserva = new Reserva();

        reserva.AgregarDetalle("Noches", 5, 70000.00m);
        reserva.AgregarDetalle("Desayuno", 2, 40000.00m);
        reserva.AgregarDetalle("Recogida en el aeropuerto", 1, 100000.00m);

        reserva.CalcularSubtotal();
        reserva.CalcularTotal();

        Assert.Equal(630700.00m, reserva.Total.Cantidad);
        Assert.Equal("COP", reserva.Total.Divisa);
    }
}