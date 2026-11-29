using AgenciaViajes.Domain.Primitives;
using System.Text.RegularExpressions;

namespace AgenciaViajes.Domain.ValueObjects
{
    public class Prefijo : ValueObject
    {
        public const int MaxLength = 10;

        public Prefijo(string value)
        {
            Value = value;
        }

        public string Value { get; private set; }

        public static Prefijo Crear(string value)
        {
            if (string.IsNullOrEmpty(value) || !Regex.IsMatch(value, @"^[A-Z\-]{1,10}$"))
            {
                throw new ArgumentException("Prefijo inválido", nameof(value));
            }

            if (value.Length > MaxLength)
            {
                throw new ArgumentException("El prefijo es demasiado largo", nameof(value));
            }

            return new Prefijo(value);
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}
