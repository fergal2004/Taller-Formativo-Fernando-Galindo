using DesignPatterns.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DesignPatterns.Infraestructure.DependencyInjection
{
    public class ServicesConfiguration
    {
        public void ConfigureServices(IServiceCollection services)
        {
            // === FIX del bug reportado por QA ===
            // Antes: AddTransient -> el contenedor creaba una MyVehiclesRepository NUEVA
            // (con su List<Vehicle> vacía) en CADA request. "Add Mustang" agregaba a una
            // instancia que se descartaba antes de que Index() leyera otra lista vacía,
            // por eso los vehículos "no se guardaban".
            //
            // Ahora: AddSingleton -> una sola instancia vive mientras corre la app, así la
            // colección en memoria PERSISTE entre requests. Esto también nos permite probar
            // la funcionalidad SIN base de datos (patrón Repository + Inversión de Dependencias):
            // cuando el esquema esté listo, basta cambiar la implementación por DBVehicleRepository
            // sin tocar el controlador.
            //
            // services.AddSingleton<IVehicleRepository, DBVehicleRepository>(); // <- al integrar BD
            services.AddSingleton<IVehicleRepository, MyVehiclesRepository>();
        }
    }
}
