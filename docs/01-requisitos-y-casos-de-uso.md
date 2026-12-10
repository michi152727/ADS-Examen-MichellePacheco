# Requisitos y casos de uso (HU-01)

**Sistema:** Glam Studio by Michelle Pacheco: gestión de citas para un salón de belleza
**Autora:** Michelle Pacheco · **Asignatura:** Análisis y Diseño de Sistemas

---

## 1. Introducción

### 1.1 Propósito
Este documento describe lo que el sistema debe hacer (requisitos) y cómo lo usan las personas (casos de uso). Sirve como base para el diseño, la programación y las pruebas.

### 1.2 Alcance
El sistema permite al personal del salón:

- Administrar clientes, servicios (con precios en lempiras), estilistas y sus horarios.
- Reservar citas con varios servicios, con cálculo automático de subtotal, ISV (15 %) y total.
- Validar el horario laboral y evitar traslapes de citas por estilista.
- Registrar el cobro de la cita (efectivo, transferencia o tarjeta).
- Consultar el reporte de citas del día.

**Fuera del alcance:** inicio de sesión y roles de usuario, reservas hechas por el propio cliente desde internet, envío de recordatorios por correo o mensaje, facturación fiscal electrónica e inventario de productos.

### 1.3 Definiciones

| Término | Significado |
|---|---|
| ISV | Impuesto sobre ventas, 15 % sobre el subtotal |
| Cita | Reserva de un cliente con un estilista en una fecha y hora |
| Detalle de cita | Cada servicio incluido en una cita, con su cantidad y precio |
| Traslape | Dos citas del mismo estilista que coinciden en algún momento |
| L | Lempiras, moneda de los precios |

---

## 2. Actores

| Actor | Descripción |
|---|---|
| **Recepcionista / Administradora** | Persona del salón que usa el sistema: registra clientes, agenda citas, cobra y consulta reportes. Es el único actor que interactúa con el sistema. |
| **Cliente** | Recibe el servicio. No usa el sistema; sus datos y citas los registra la recepcionista. |
| **Estilista** | Presta el servicio. No usa el sistema; sus horarios y citas los administra la recepcionista. |

---

## 3. Requisitos funcionales

| ID | Requisito | Prioridad |
|---|---|---|
| RF-01 | El sistema debe permitir crear, consultar, editar y eliminar clientes. | Alta |
| RF-02 | El sistema debe permitir crear, consultar, editar y eliminar servicios con nombre, categoría, precio en lempiras y duración. | Alta |
| RF-03 | El sistema debe permitir crear, consultar, editar y eliminar estilistas. | Alta |
| RF-04 | El sistema debe permitir definir el horario laboral de cada estilista. | Alta |
| RF-05 | El sistema debe permitir reservar una cita para un cliente con un estilista, en una fecha y hora, con uno o más servicios. | Alta |
| RF-06 | El sistema debe calcular automáticamente el subtotal, el ISV (15 %) y el total de la cita, y mostrarlos en vivo al armar la cita. | Alta |
| RF-07 | El sistema debe rechazar una cita que quede fuera del horario laboral del estilista. | Alta |
| RF-08 | El sistema debe rechazar una cita que se traslape con otra del mismo estilista. | Alta |
| RF-09 | El sistema debe permitir consultar las citas y filtrarlas. | Media |
| RF-10 | El sistema debe permitir registrar el cobro de una cita en efectivo, transferencia o tarjeta. | Alta |
| RF-11 | El sistema debe mostrar un reporte de las citas del día, que se pueda imprimir. | Media |
| RF-12 | El sistema debe mostrar un panel de inicio (dashboard) con un resumen del negocio. | Baja |
| RF-13 | El sistema debe mostrar mensajes de error claros cuando una operación no es válida. | Media |

---

## 4. Requisitos no funcionales

| ID | Requisito |
|---|---|
| RNF-01 | **Tecnología:** API en ASP.NET Core (.NET 10), base de datos SQL Server con Entity Framework Core (Code First) y frontend en HTML, CSS, JavaScript y Bootstrap 5. |
| RNF-02 | **Arquitectura:** el backend se divide en 3 proyectos: API, Datos y Lógica. |
| RNF-03 | **Instalación:** la base de datos se crea con migraciones (`dotnet ef database update`), sin scripts SQL manuales. |
| RNF-04 | **Datos de prueba:** la base inicia con datos de ejemplo (servicios, estilistas, clientes, horarios y citas). |
| RNF-05 | **Documentación de la API:** debe estar disponible en Swagger. |
| RNF-06 | **Manejo de errores:** un middleware global convierte las excepciones en respuestas JSON claras. |
| RNF-07 | **Usabilidad:** interfaz responsiva (Bootstrap) que se vea bien en computadora y en celular. |
| RNF-08 | **Mantenibilidad:** código organizado en capas, con DTOs y servicios, y control de versiones en Git y GitHub. |
| RNF-09 | **Moneda y formato:** los montos se muestran en lempiras. |

---

## 5. Reglas de negocio

| ID | Regla |
|---|---|
| RN-01 | Subtotal = suma de (cantidad × precio) de cada servicio de la cita. |
| RN-02 | ISV = subtotal × 15 %. Total = subtotal + ISV. |
| RN-03 | Una cita solo puede agendarse dentro del horario laboral del estilista para ese día. |
| RN-04 | Un estilista no puede tener dos citas que se traslapen en el tiempo. |
| RN-05 | La duración de la cita es la suma de las duraciones de sus servicios. |
| RN-06 | Cada detalle conserva el precio que tenía el servicio al reservar, así un cambio de precio posterior no altera citas anteriores. |
| RN-07 | Los métodos de pago válidos son efectivo, transferencia y tarjeta. |

---

## 6. Diagrama de casos de uso

```mermaid
flowchart LR
    R(["👤 Recepcionista /<br/>Administradora"])

    subgraph SIS ["Glam Studio by Michelle Pacheco"]
        CU01(["CU-01 Gestionar clientes"])
        CU02(["CU-02 Gestionar servicios"])
        CU03(["CU-03 Gestionar estilistas"])
        CU04(["CU-04 Gestionar horarios"])
        CU05(["CU-05 Reservar cita"])
        CU06(["CU-06 Consultar y filtrar citas"])
        CU07(["CU-07 Registrar cobro"])
        CU08(["CU-08 Ver reporte del día"])
        CU09(["CU-09 Ver dashboard"])
        V1(["Validar horario laboral"])
        V2(["Validar traslape"])
        V3(["Calcular subtotal, ISV y total"])
    end

    R --- CU01
    R --- CU02
    R --- CU03
    R --- CU04
    R --- CU05
    R --- CU06
    R --- CU07
    R --- CU08
    R --- CU09

    CU05 -. "«include»" .-> V1
    CU05 -. "«include»" .-> V2
    CU05 -. "«include»" .-> V3
```

---

## 7. Especificación de casos de uso

### CU-01 Gestionar clientes
| Campo | Detalle |
|---|---|
| Actor | Recepcionista |
| Descripción | Crear, consultar, editar y eliminar clientes. |
| Precondición | La API y la base de datos están en ejecución. |
| Flujo principal | 1. Entra a **Clientes**. 2. El sistema muestra la lista. 3. Elige **Nuevo**, llena los datos y guarda. 4. El sistema valida, guarda y actualiza la lista. |
| Flujos alternos | A1. Faltan datos obligatorios: el sistema muestra el error y no guarda. A2. Edita o elimina un cliente existente desde la lista. |
| Postcondición | El cliente queda registrado, modificado o eliminado. |

### CU-02 Gestionar servicios
| Campo | Detalle |
|---|---|
| Actor | Recepcionista |
| Descripción | Administrar el catálogo de servicios con categoría, precio en lempiras y duración. |
| Precondición | Existen categorías de servicio. |
| Flujo principal | 1. Entra a **Servicios**. 2. Elige **Nuevo** o un servicio existente. 3. Indica nombre, categoría, precio y duración. 4. Guarda y el sistema actualiza el catálogo. |
| Flujos alternos | A1. Precio o duración inválidos (cero o negativos): el sistema rechaza el dato. |
| Postcondición | El catálogo queda actualizado. |

### CU-03 Gestionar estilistas
| Campo | Detalle |
|---|---|
| Actor | Recepcionista |
| Descripción | Crear, consultar, editar y eliminar estilistas. |
| Precondición | La API está en ejecución. |
| Flujo principal | 1. Entra a **Estilistas**. 2. Crea o edita un estilista con sus datos. 3. Guarda. |
| Flujos alternos | A1. Datos incompletos: el sistema muestra el error. |
| Postcondición | El estilista queda disponible para recibir citas. |

### CU-04 Gestionar horarios
| Campo | Detalle |
|---|---|
| Actor | Recepcionista |
| Descripción | Definir los días y las horas en que trabaja cada estilista. |
| Precondición | El estilista existe. |
| Flujo principal | 1. Entra a **Horarios**. 2. Elige el estilista. 3. Registra día, hora de inicio y hora de fin. 4. Guarda. |
| Flujos alternos | A1. La hora de fin es menor o igual que la de inicio: el sistema lo rechaza. |
| Postcondición | El horario queda registrado y se usa para validar citas. |

### CU-05 Reservar cita
| Campo | Detalle |
|---|---|
| Actor | Recepcionista |
| Descripción | Agendar una cita con uno o más servicios, calculando el total. |
| Precondición | Existen el cliente, el estilista con horario y los servicios. |
| Flujo principal | 1. Entra a **Citas** y elige **Nueva cita**. 2. Selecciona cliente, estilista, fecha y hora. 3. Agrega uno o más servicios con su cantidad. 4. El sistema muestra subtotal, ISV y total en vivo. 5. Confirma. 6. El sistema valida horario y traslape, guarda la cita y sus detalles, y confirma. |
| Flujos alternos | A1. La hora cae fuera del horario del estilista: el sistema muestra el error y no guarda (RN-03). A2. La cita se traslapa con otra del mismo estilista: el sistema muestra el error y no guarda (RN-04). A3. No se agregó ningún servicio: el sistema pide al menos uno. |
| Postcondición | La cita queda registrada con sus detalles y totales. |
| Reglas | RN-01, RN-02, RN-03, RN-04, RN-05, RN-06 |

### CU-06 Consultar y filtrar citas
| Campo | Detalle |
|---|---|
| Actor | Recepcionista |
| Descripción | Ver las citas registradas y filtrarlas. |
| Precondición | Existen citas. |
| Flujo principal | 1. Entra a **Citas**. 2. El sistema lista las citas. 3. Aplica filtros. 4. El sistema muestra el resultado. |
| Flujos alternos | A1. Ninguna cita cumple el filtro: el sistema muestra una lista vacía. |
| Postcondición | Ninguna; es una consulta. |

### CU-07 Registrar cobro
| Campo | Detalle |
|---|---|
| Actor | Recepcionista |
| Descripción | Cobrar una cita en efectivo, transferencia o tarjeta. |
| Precondición | La cita existe y no está pagada. |
| Flujo principal | 1. En **Citas**, elige **Cobrar** en la cita. 2. El sistema muestra el total. 3. Elige el método de pago. 4. Confirma y el sistema registra el pago. |
| Flujos alternos | A1. La cita ya está pagada: el sistema lo impide. |
| Postcondición | El pago queda ligado a la cita. |
| Reglas | RN-07 |

### CU-08 Ver reporte de citas del día
| Campo | Detalle |
|---|---|
| Actor | Recepcionista |
| Descripción | Consultar e imprimir las citas de una fecha, con sus totales. |
| Precondición | La API está en ejecución. |
| Flujo principal | 1. Entra a **Reportes**. 2. Elige la fecha (por defecto hoy). 3. El sistema muestra las citas del día. 4. Opcionalmente pulsa **Imprimir**. |
| Flujos alternos | A1. No hay citas ese día: el sistema lo indica. |
| Postcondición | Ninguna; es una consulta. |

### CU-09 Ver dashboard
| Campo | Detalle |
|---|---|
| Actor | Recepcionista |
| Descripción | Ver el resumen del negocio al abrir el sistema. |
| Precondición | La API está en ejecución. |
| Flujo principal | 1. Abre el sistema. 2. El sistema muestra el panel de inicio con sus indicadores. |
| Postcondición | Ninguna; es una consulta. |

---

## 8. Trazabilidad

| Requisito | Caso de uso |
|---|---|
| RF-01 | CU-01 |
| RF-02 | CU-02 |
| RF-03 | CU-03 |
| RF-04 | CU-04 |
| RF-05, RF-06, RF-07, RF-08 | CU-05 |
| RF-09 | CU-06 |
| RF-10 | CU-07 |
| RF-11 | CU-08 |
| RF-12 | CU-09 |
| RF-13 | Todos |
