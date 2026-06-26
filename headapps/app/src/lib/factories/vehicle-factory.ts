import { Vehicle } from "../types/vehicle";
import { v4 as uuid } from "uuid";

/**
 * Factory Method (versión TypeScript de los mismos patrones del backend .NET).
 *
 * Centraliza la creación de vehículos: un solo lugar arma el objeto con sus
 * valores por defecto (rol del Builder), incluido el AÑO ACTUAL en vez de un
 * año hardcodeado. Agregar un modelo nuevo (p. ej. "Escape") no obliga a tocar
 * la server action ni el componente.
 */
export function vehicleFactory(model: string, brand = "Ford"): Vehicle {
  return {
    id: uuid(),
    brand,
    model,
    year: new Date().getFullYear(), // año actual, ya no fijo en 2025
  };
}
