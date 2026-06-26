using System;
using DesignPatterns.Models;

namespace DesignPatterns.Builders
{
    /// <summary>
    /// Patrón BUILDER.
    ///
    /// Construye un Vehicle paso a paso con una API fluida en lugar de un
    /// constructor con muchos parámetros (evita el anti-patrón "telescoping constructor").
    ///
    /// Negocio pidió: agregar el AÑO ACTUAL + 20 propiedades por defecto en el próximo
    /// sprint. Con Builder, esos valores por defecto se inicializan en UN SOLO lugar
    /// (el método Build). El próximo sprint solo se agregan métodos WithXxx() y se setean
    /// los nuevos defaults aquí, sin modificar constructores ni los puntos donde se crean
    /// los vehículos (principio OCP: abierto a extensión, cerrado a modificación).
    /// </summary>
    public class VehicleBuilder
    {
        private string _color = "white";
        private string _brand = "Generic";
        private string _model = "Generic";

        public VehicleBuilder WithColor(string color)
        {
            _color = color;
            return this; // se retorna el mismo builder para encadenar llamadas
        }

        public VehicleBuilder WithBrand(string brand)
        {
            _brand = brand;
            return this;
        }

        public VehicleBuilder WithModel(string model)
        {
            _model = model;
            return this;
        }

        /// <summary>
        /// Arma el vehículo final y aplica TODAS las propiedades por defecto.
        /// </summary>
        public Vehicle Build()
        {
            var vehicle = new Car(_color, _brand, _model);

            // --- Propiedades por defecto (Negocio) ---
            vehicle.Year = DateTime.Now.Year; // año actual

            // NOTA PRÓXIMO SPRINT: las 20 propiedades por defecto restantes se setean
            // aquí mismo. Ejemplos de cómo quedarían (descomentar cuando existan en Vehicle):
            // vehicle.TransmissionType = "Automatic";
            // vehicle.Doors = 4;
            // ...hasta 20 más. Ningún call-site cambia.

            return vehicle;
        }
    }
}
