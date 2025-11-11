namespace Net.Practicas.Usuarios.Application.Interfaces.Security
{
    public interface IPasswordHasherSecurity
    {
        string Generar(string password);
    }
}
