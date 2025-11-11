using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Net.Practicas.Usuarios.Application.Interfaces.Repositories;
using Net.Practicas.Usuarios.Infraestructure.Persistence;
using Net.Practicas.Usuarios.Infraestructure.Repositories;

namespace Net.Practicas.Usuarios.Infraestructure
{
    public static class InfraestructureServiceRegistration
    {
        public static IServiceCollection AddInfraestructureServices(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<UsuarioDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"), sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null);
                }));
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();

            return services;
        }
    }
}