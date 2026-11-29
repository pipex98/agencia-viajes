using AgenciaViajes.Domain.Primitives;
using System.Net.Mail;

namespace AgenciaViajes.Domain.ValueObjects
{
    public class Email : ValueObject
    {
        public const int MaxLength = 150;

        public string Value { get; private set; }

        public Email(string value)
        {
            if (!EsEmailValido(value))
            {
                throw new ArgumentException("Formato de email invalido", nameof(value));
            }

            if (value.Length > MaxLength)
            {
                throw new ArgumentException("El email es demasiado largo", nameof(value));
            }

            Value = value;
        }

        private static bool EsEmailValido(string email)
        {
            try
            {
                var direccionCorreo = new MailAddress(email);

                return direccionCorreo.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}
