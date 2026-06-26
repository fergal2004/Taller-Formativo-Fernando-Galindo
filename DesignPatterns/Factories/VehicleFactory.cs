using DesignPatterns.Builders;
using DesignPatterns.Models;

namespace DesignPatterns.Factories
{
    /// <summary>
    /// Patrón FACTORY METHOD.
    ///
    /// El "Creator" abstracto define el método fábrica CreateVehicle(). Cada modelo
    /// concreto (Mustang, Explorer, Escape...) tiene su propia fábrica que decide CÓMO
    /// se construye ese vehículo. El controlador deja de hacer `new Car(...)` directo,
    /// por lo que agregar un modelo nuevo NO obliga a tocar el controlador (principio OCP)
    /// y este depende de la abstracción, no de la clase concreta (principio DIP).
    ///
    /// Cada fábrica reutiliza el VehicleBuilder, así los valores por defecto (año actual,
    /// y las 20 props del próximo sprint) viven en un solo lugar.
    /// </summary>
    public abstract class VehicleFactory
    {
        // Factory Method: las subclases deciden qué vehículo concreto retornar.
        public abstract Vehicle CreateVehicle();
    }

    /// <summary>Crea el modelo Mustang (red / Ford).</summary>
    public class MustangFactory : VehicleFactory
    {
        public override Vehicle CreateVehicle() =>
            new VehicleBuilder()
                .WithColor("red")
                .WithBrand("Ford")
                .WithModel("Mustang")
                .Build();
    }

    /// <summary>Crea el modelo Explorer (red / Ford).</summary>
    public class ExplorerFactory : VehicleFactory
    {
        public override Vehicle CreateVehicle() =>
            new VehicleBuilder()
                .WithColor("red")
                .WithBrand("Ford")
                .WithModel("Explorer")
                .Build();
    }

    /// <summary>
    /// Nuevo modelo solicitado: Escape (red / Ford).
    /// Agregarlo fue solo crear esta clase: ninguna otra parte del sistema cambió.
    /// </summary>
    public class EscapeFactory : VehicleFactory
    {
        public override Vehicle CreateVehicle() =>
            new VehicleBuilder()
                .WithColor("red")
                .WithBrand("Ford")
                .WithModel("Escape")
                .Build();
    }
}
