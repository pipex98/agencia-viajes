namespace AgenciaViajes.Application.Abstractions
{
    public interface IPasswordHasherService
    {
        string Hash(string password);

        bool Validate(string password, string hashedPassword);
    }
}
