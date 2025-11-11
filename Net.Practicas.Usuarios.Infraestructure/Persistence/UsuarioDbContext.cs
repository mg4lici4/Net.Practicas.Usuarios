using Microsoft.EntityFrameworkCore;
using Net.Practicas.Usuarios.Domain.Entities;

namespace Net.Practicas.Usuarios.Infraestructure.Persistence
{
    public class UsuarioDbContext(DbContextOptions<UsuarioDbContext> options) : DbContext(options)
    {
        public DbSet<UsuarioEntity> Usuarios { get; set; }
    }
}
