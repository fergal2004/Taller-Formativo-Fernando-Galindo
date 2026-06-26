# Taller Formativo — Principios SOLID y Patrones de Diseño

Aplicación de gestión de vehículos (**Codificando Con Patrones Cía. Ltda.**) sobre la que se
identificaron problemas de diseño y se aplicaron patrones para resolverlos. El proyecto incluye
un backend **.NET 8 (ASP.NET Core MVC)** y una migración del core a **Next.js 16 (TypeScript)**.

**Autor:** Fernando Galindo

## 🎥 Video de evidencia

> 📌 **Ver el video (contexto general del proyecto y demo local):**
> **[➡️ AQUÍ VA EL LINK DEL VIDEO]**

## 🎯 Objetivo del taller

Analizar el código base, identificar las malas prácticas y restricciones, y aplicar los
patrones de diseño adecuados para mejorar la solución, justificando cada decisión.

## 🧩 Patrones aplicados

| Patrón | Problema que resuelve |
|--------|-----------------------|
| **Repository + Inyección de Dependencias (Singleton)** | Bug de QA: los vehículos no persistían (era un problema de ciclo de vida). Permite además probar sin base de datos. |
| **Builder** | Agregar el año actual + 20 propiedades por defecto del próximo sprint en un solo punto de extensión (principio Open/Closed). |
| **Factory Method** | Crear nuevos modelos (Mustang, Explorer, **Escape**) sin modificar el controlador. |
| **SOLID** (transversal) | SRP, OCP, LSP, ISP, DIP a lo largo de toda la solución. |

## 🛠️ Stack

- **Backend:** .NET 8 — ASP.NET Core MVC
- **Frontend (migración):** Next.js 16 + TypeScript

## ▶️ Cómo ejecutar

### Backend (.NET)

```bash
cd DesignPatterns
dotnet run
```

Abrir la URL que indique la consola (p. ej. `https://localhost:5001`).
*(Si falta el runtime 8.0: `DOTNET_ROLL_FORWARD=Major dotnet run`.)*

### Frontend (Next.js)

```bash
cd headapps/app
npm install
npm run dev
```

Abrir `http://localhost:3000`.

## 📂 Estructura relevante

```
DesignPatterns/
├── Builders/VehicleBuilder.cs           # Patrón Builder
├── Factories/VehicleFactory.cs          # Patrón Factory Method (Mustang/Explorer/Escape)
├── Repositories/                        # Patrón Repository (memoria / BD)
├── Controllers/HomeController.cs        # Usa las fábricas
├── Models/Vehicle.cs                    # + propiedad Year
└── Infraestructure/DependencyInjection/ # Registro Singleton del repositorio

headapps/app/                            # Migración a Next.js
└── src/lib/factories/vehicle-factory.ts # Factory + año actual
```
