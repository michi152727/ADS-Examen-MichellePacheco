# Diagrama de arquitectura (HU-02)

## 1. Vista general

```mermaid
flowchart LR
    U(["👤 Recepcionista"])

    subgraph FE ["Frontend · http://localhost:5500"]
        direction TB
        P["Páginas HTML + Bootstrap 5"]
        M["JavaScript (módulos ES)"]
        C["config.js<br/>API_URL"]
        P --> M --> C
    end

    subgraph BE ["Backend · .NET 10 · https://localhost:7151"]
        direction TB
        subgraph API ["Salon_Backend (API)"]
            direction TB
            MW["Middleware de excepciones"]
            CORS["CORS"]
            CT["Controladores"]
            SW["Swagger"]
        end
        subgraph LOG ["Salon_Backend.Logica"]
            direction TB
            SV["Servicios"]
            DT["DTOs"]
            RG["Reglas: ISV 15 %,<br/>horario laboral, traslape"]
        end
        subgraph DAT ["Salon_Backend.Datos"]
            direction TB
            CX["DbContext (EF Core 10)"]
            EN["Entidades"]
            MG["Migraciones y HasData"]
        end
        API --> LOG --> DAT
    end

    DB[("SQL Server<br/>.\SQLEXPRESS07<br/>base SalonBelleza")]

    U --> FE
    FE -- "HTTP / JSON" --> API
    DAT -- "EF Core" --> DB
```

## 2. Capas del backend

| Proyecto | Responsabilidad | Contiene |
|---|---|---|
| **Salon_Backend** (API) | Recibe las peticiones HTTP y devuelve respuestas JSON. | Controladores, middleware de excepciones, CORS, Swagger, `appsettings.json` |
| **Salon_Backend.Logica** | Reglas de negocio. No sabe de HTTP. | Servicios, DTOs, validaciones (ISV, horario, traslape) |
| **Salon_Backend.Datos** | Acceso a la base de datos. | DbContext, entidades, configuración Fluent API, migraciones, datos de prueba |

**Regla de dependencia:** API → Lógica → Datos. Una capa solo conoce a la que está debajo, por eso un cambio en la base no obliga a rehacer los controladores.

## 3. Tecnologías

| Capa | Tecnología |
|---|---|
| Frontend | HTML, CSS, JavaScript (módulos ES), Bootstrap 5 |
| API | ASP.NET Core Web API, .NET 10 |
| Acceso a datos | Entity Framework Core 10 (Code First) |
| Base de datos | SQL Server (SQLEXPRESS07) |
| Documentación de la API | Swagger |
| Herramientas | Visual Studio, VS Code, SSMS, Git y GitHub, Trello |

## 4. Flujo de una petición: reservar una cita

```mermaid
sequenceDiagram
    actor R as Recepcionista
    participant F as Frontend (JS)
    participant C as Controlador
    participant S as Servicio de citas
    participant D as DbContext
    participant B as SQL Server

    R->>F: Completa la nueva cita y confirma
    F->>C: POST /api/citas (JSON)
    C->>S: Crear cita (DTO)
    S->>D: Consulta horario del estilista
    D->>B: SELECT
    B-->>D: Horarios
    S->>S: Valida horario laboral
    S->>D: Consulta citas del estilista
    D->>B: SELECT
    B-->>D: Citas existentes
    S->>S: Valida traslape
    S->>S: Calcula subtotal, ISV 15 % y total
    S->>D: Guarda cita y detalles
    D->>B: INSERT
    B-->>D: OK
    S-->>C: Cita creada (DTO)
    C-->>F: 201 Created
    F-->>R: Muestra la cita confirmada

    Note over F,S: Si una regla falla, el middleware devuelve un error JSON
```

## 5. Estructura del repositorio

```
ADS-Examen-MichellePacheco/
├── backend/                  (antes Salon_Backend)
│   ├── Salon_Backend/        API
│   ├── Salon_Backend.Logica/ Servicios, DTOs, reglas
│   └── Salon_Backend.Datos/  DbContext, entidades, Migrations
├── frontend/                 HTML, CSS, JS
├── docs/                     Análisis y diseño
├── .gitignore
└── README.md
```
