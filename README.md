\# Glam Studio by Michelle Pacheco



Sistema de gestión de citas para un salón de belleza.

Examen práctico de Análisis y Diseño de Sistemas.



\- \*\*Alumna:\*\* Michelle Pacheco

\- \*\*Catedrático:\*\* Ing. Edwin Orlando Franco Gavarrete

\- \*\*Tablero de Trello:\*\* https://trello.com/b/jlBze0fh/ads-salonbelleza-michellepcheco



\## Funcionalidades



\- Administración de clientes, servicios (precios en lempiras), estilistas y horarios.

\- Reserva de citas con cálculo automático de subtotal, ISV del 15 % y total.

\- Validación del horario laboral y de traslapes de cada estilista.

\- Registro de pagos en efectivo, transferencia o tarjeta.

\- Reporte de citas del día.



\## Tecnologías



| Capa | Tecnología |

| --- | --- |

| Base de datos | SQL Server + Entity Framework Core 10 (Code First) |

| Backend | ASP.NET Core Web API (.NET 10), 3 proyectos: API, .Datos y .Logica |

| Frontend | HTML, CSS, JavaScript y Bootstrap 5 |

| Planificación | Trello (22 historias de usuario, HU-01 a HU-22) |

| Control de versiones | Git y GitHub |



\## Estructura del repositorio



\- `backend/` solución con los proyectos Salon\_Backend, Salon\_Backend.Datos y Salon\_Backend.Logica (incluye Migrations).

\- `frontend/` pantallas: login, dashboard, clientes, servicios, estilistas, horarios, citas y reportes.

\- `docs/` requisitos y casos de uso, diagrama ER y arquitectura.



\## Requisitos previos



\- .NET SDK 10

\- SQL Server o SQL Server Express

\- Herramienta de EF Core: `dotnet tool install --global dotnet-ef`

\- Un navegador web



\## Instalación paso a paso



1\. Clonar el repositorio:



```

git clone https://github.com/michi152727/ADS-Examen-MichellePacheco.git

cd ADS-Examen-MichellePacheco/backend

```



2\. Abrir `Salon\_Backend/appsettings.json` y ajustar la cadena de conexión a su servidor de SQL Server. Por defecto usa `Server=.\\SQLEXPRESS07;Database=SalonBelleza;Trusted\_Connection=True;TrustServerCertificate=True;`



3\. Crear la base de datos con sus datos de prueba desde las migraciones (sin scripts SQL):



```

dotnet ef database update --project Salon\_Backend.Datos --startup-project Salon\_Backend

```



4\. Ejecutar la API:



```

dotnet run --project Salon\_Backend

```



La API queda en `http://localhost:5268`.



5\. Abrir Swagger para probar los endpoints: `http://localhost:5268/swagger`



6\. Con la API encendida, abrir en el navegador el archivo `frontend/login.html` (o `frontend/index.html`).



\## Datos de prueba



La base se crea con 5 categorías, 15 servicios, 5 estilistas, 6 clientes, 30 horarios (lunes a sábado, 8:00 a 18:00), 5 citas y 10 detalles de cita.



\## Endpoints



La documentación completa de los endpoints está en Swagger: `http://localhost:5268/swagger`



\## Capturas



Las capturas de pantalla están en la carpeta `docs/capturas/`.

