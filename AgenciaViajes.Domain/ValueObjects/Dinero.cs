using AgenciaViajes.Domain.Primitives;

namespace AgenciaViajes.Domain.ValueObjects
{
    public class Dinero : ValueObject
    {
        public decimal Cantidad { get; private set; }

        public string Divisa { get; set; } = string.Empty;

        private Dinero(decimal cantidad, string divisa)
        {
            if (cantidad < 0)
            {
                throw new ArgumentException("El monto no puede ser negativo.", nameof(cantidad));
            }

            if (string.IsNullOrWhiteSpace(divisa))
            {
                throw new ArgumentException("El código de moneda es obligatorio.", nameof(divisa));
            }

            var normalizada = divisa.Trim().ToUpperInvariant();

            if (normalizada.Length != 3 || !normalizada.All(char.IsLetter))
            {
                throw new ArgumentException(
                    $"Código de divisa no válido '{divisa}'. Se esperaba un código ISO 4217 de 3 letras.",
                    nameof(divisa));
            }

            Cantidad = Math.Round(cantidad, 2, MidpointRounding.AwayFromZero);
            Divisa = normalizada;
        }

        public static Dinero Crear(decimal cantidad, string divisa)
        {
            return new Dinero(cantidad, divisa);
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Cantidad;
            yield return Divisa;
        }
    }
}
