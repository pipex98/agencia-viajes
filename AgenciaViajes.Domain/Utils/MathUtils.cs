namespace AgenciaViajes.Domain.Utils
{
    public static class MathUtils
    {
        public static decimal RedondearDecimal(decimal valor, int decimales = 2)
        {
            return Math.Round(valor, decimales);
        }
    }
}
