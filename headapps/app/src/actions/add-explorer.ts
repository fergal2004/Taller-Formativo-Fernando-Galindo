"use server";

import { VehicleService } from "@/lib/services/vehicle";
import { vehicleFactory } from "@/lib/factories/vehicle-factory";
import { revalidatePath } from "next/cache";

export async function addExplorer() {
  const service = new VehicleService();

  // El vehículo se crea con la fábrica (año actual + defaults), no inline.
  service.add(vehicleFactory("Explorer"));

  // FIX del botón: revalidamos la ruta para que el Server Component VehicleList
  // se vuelva a renderizar con la lista actualizada. Antes el cliente hacía
  // window.location.reload() que corría en CARRERA con esta server action async,
  // por eso el vehículo a veces no aparecía.
  revalidatePath("/");
}
