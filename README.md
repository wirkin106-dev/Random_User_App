# Random User Generator App

Aplicación de consola en **C# (.NET 8)** que obtiene perfiles de usuarios aleatorios desde la API pública [randomuser.me](https://randomuser.me/api/) usando programación asíncrona y concurrente.

---

## ¿Qué hace la aplicación?

1. Pregunta cuántos usuarios aleatorios se desean obtener
2. Lanza todas las solicitudes **al mismo tiempo** (de forma concurrente)
3. Muestra el progreso en tiempo real mientras se obtienen los datos
4. Presenta el **nombre completo, género, email y país** de cada usuario
5. Si ocurre un error de conexión, **reintenta automáticamente** hasta 3 veces
6. Al finalizar, permite buscar más usuarios o salir de la aplicación

---

## Estructura del proyecto

```
RandomUserApp/
├── Program.cs                  # Punto de entrada y flujo principal
├── Models/
│   └── User.cs                 # Modelo de datos del usuario
├── Services/
│   ├── IUserFetcher.cs         # Interfaz del servicio (Principio DIP)
│   └── RandomUserFetcher.cs    # Lógica de solicitudes a la API (Principio SRP)
├── Helpers/
│   └── UserPrinter.cs          # Muestra usuarios en consola (Principio SRP)
└── README.md
```

---

## Principios SOLID aplicados

| Principio | Dónde se aplica |
|-----------|-----------------|
| **S – Responsabilidad Única** | Cada clase tiene una sola tarea: `RandomUserFetcher` obtiene datos, `UserPrinter` los muestra, `User` solo los almacena. |
| **D – Inversión de Dependencias** | `Program.cs` depende de `IUserFetcher` (abstracción), no de `RandomUserFetcher` directamente. Si se cambia la API, solo se cambia esa clase. |

---

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Conexión a internet

---

## Cómo ejecutar

```bash
# 1. Clonar el repositorio
git clone https://github.com/tu-usuario/RandomUserApp.git
cd RandomUserApp

# 2. Ejecutar la aplicación
dotnet run
```

---

## Ejemplo de salida

```
╔══════════════════════════════════╗
║     Random User Generator App   ║
╚══════════════════════════════════╝

¿Cuántos usuarios aleatorios desea obtener? 3

Buscando 3 usuario(s) de forma asíncrona...

  → Progreso: 3/3 usuario(s) obtenido(s)...
──────────────────────────────────────────
  3 usuario(s) encontrado(s)
──────────────────────────────────────────

  Usuario #1
  Nombre  : Jennie Nichols
  Género  : Femenino
  Email   : jennie.nichols@example.com
  País    : United States
──────────────────────────────────────────

¿Desea buscar más usuarios? (s/n):
```