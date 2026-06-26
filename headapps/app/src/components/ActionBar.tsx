"use client";

import { addExplorer } from "@/actions/add-explorer";

export const ActionBar = () => {
  return (
    <div className="mb-4 flex w-full justify-end">
      {/*
        El form llama directamente a la server action. Ya NO usamos
        onSubmit + window.location.reload(): ese reload corría en carrera con la
        server action async y a veces refrescaba ANTES de guardar el vehículo.
        Ahora la propia action hace revalidatePath("/") y Next.js re-renderiza
        la lista automáticamente.
      */}
      <form action={addExplorer}>
        <button
          type="submit"
          className="rounded bg-blue-500 px-4 py-2 font-semibold text-white hover:bg-blue-600"
        >
          Add Explorer
        </button>
      </form>
    </div>
  );
};
