using Microsoft.Extensions.DependencyInjection;
using Salon_Backend.Logica.Services;

namespace Salon_Backend.Logica;

public static class DependencyInjection
{
    public static IServiceCollection AddLogica(this IServiceCollection services)
    {
        services.AddScoped<ICategoriaServicioService, CategoriaServicioService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IServicioService, ServicioService>();
        services.AddScoped<IEstilistaService, EstilistaService>();
        services.AddScoped<IHorarioService, HorarioService>();
        services.AddScoped<ICitaService, CitaService>();
        services.AddScoped<IPagoService, PagoService>();
        return services;
    }
}
