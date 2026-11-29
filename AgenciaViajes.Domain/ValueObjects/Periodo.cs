using AgenciaViajes.Domain.Primitives;
using System.Globalization;

namespace AgenciaViajes.Domain.ValueObjects
{
    public class Periodo : ValueObject
    {
        public const int MaxLength = 6;

        public Periodo(string value)
        {
            Value = value;
        }

        public string Value { get; private set; }

        public static Periodo Crear(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("El periodo no puede estar vacío", nameof(value));
            }

            if (value.Length > MaxLength)
            {
                throw new ArgumentException("El periodo es demasiado largo", nameof(value));
            }

            if (!DateTime.TryParseExact(value, "yyyyMM", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                throw new ArgumentException("El periodo debe tener el formato YYYYMM (ej: 202610)", nameof(value));
            }

            return new Periodo(value);
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}
