using Microsoft.Extensions.DependencyInjection;
using Net.Practicas.Usuarios.Application.Interfaces.Security;
using Net.Practicas.Usuarios.Application.Security;
using System.Reflection;

namespace Net.Practicas.Usuarios.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IPasswordHasherSecurity, PasswordHasherSecurity>();

            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            return services;
        }
    }
}
