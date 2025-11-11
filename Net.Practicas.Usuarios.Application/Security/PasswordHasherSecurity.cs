using Microsoft.AspNetCore.Identity;
using Net.Practicas.Usuarios.Application.Interfaces.Security;


namespace Net.Practicas.Usuarios.Application.Security
{
    public class PasswordHasherSecurity : IPasswordHasherSecurity
    {
        private readonly PasswordHasher<object> _passwordHasher = new();
        public string Generar(string password)
        {
            return _passwordHasher.HashPassword(null!, password);
        }
    }
}
