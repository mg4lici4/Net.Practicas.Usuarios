using Microsoft.EntityFrameworkCore;
using Net.Practicas.Usuarios.Infraestructure.Persistence;

namespace Net.Practicas.Usuarios.Api.Test.Infrastructure
{
    public class BasePruebas
    {
        protected static UsuarioDbContext ConstruirContextoUsuarios()
        {
            var opciones = new DbContextOptionsBuilder<UsuarioDbContext>()
                .UseSqlite(@"Data Source=C:\Proyectos\Practicas\usuarios.db;")
                .Options;

            var dbContext = new UsuarioDbContext(opciones);
            dbContext.Database.EnsureCreated();

            return dbContext;
        }
    }
}
