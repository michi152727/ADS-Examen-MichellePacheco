# Diagrama entidad-relación (HU-02)

Modelo de datos de **Glam Studio by Michelle Pacheco**, implementado con Entity Framework Core (Code First) en SQL Server, base `SalonBelleza`.

## 1. Diagrama

```mermaid
erDiagram
    CategoriaServicio ||--o{ Servicio : "agrupa"
    Cliente ||--o{ Cita : "reserva"
    Estilista ||--o{ Cita : "atiende"
    Estilista ||--o{ Horario : "trabaja en"
    Cita ||--|{ DetalleCita : "contiene"
    Servicio ||--o{ DetalleCita : "se incluye en"
    Cita ||--o{ Pago : "se cobra con"

    CategoriaServicio {
        int Id PK
        string Nombre
        string Descripcion
    }
    Servicio {
        int Id PK
        string Nombre
        string Descripcion
        decimal Precio "en lempiras"
        int DuracionMinutos
        int CategoriaServicioId FK
    }
    Cliente {
        int Id PK
        string Nombre
        string Apellido
        string Telefono
        string Correo
    }
    Estilista {
        int Id PK
        string Nombre
        string Apellido
        string Telefono
        string Especialidad
    }
    Horario {
        int Id PK
        int EstilistaId FK
        int DiaSemana
        time HoraInicio
        time HoraFin
    }
    Cita {
        int Id PK
        int ClienteId FK
        int EstilistaId FK
        datetime FechaHoraInicio
        datetime FechaHoraFin
        string Estado
        decimal Subtotal
        decimal Isv "15 por ciento"
        decimal Total
    }
    DetalleCita {
        int Id PK
        int CitaId FK
        int ServicioId FK
        int Cantidad
        decimal PrecioUnitario
        decimal Subtotal
    }
    Pago {
        int Id PK
        int CitaId FK
        decimal Monto
        string MetodoPago "Efectivo, Transferencia, Tarjeta"
        datetime FechaPago
    }
```

## 2. Descripción de las entidades

| Entidad | Propósito |
|---|---|
| **CategoriaServicio** | Agrupa los servicios (por ejemplo cabello, uñas, rostro). |
| **Servicio** | Servicio que ofrece el salón, con precio en lempiras y duración. |
| **Cliente** | Persona que reserva citas. |
| **Estilista** | Profesional que presta los servicios. |
| **Horario** | Día y franja horaria en que trabaja un estilista. |
| **Cita** | Reserva de un cliente con un estilista. Es el **maestro**; guarda subtotal, ISV y total. |
| **DetalleCita** | Cada servicio de la cita con su cantidad y precio. Es el **detalle** del maestro-detalle. |
| **Pago** | Cobro de una cita con su método y monto. |

## 3. Relaciones

| Relación | Cardinalidad | Explicación |
|---|---|---|
| CategoriaServicio → Servicio | 1 a N | Una categoría agrupa muchos servicios; cada servicio tiene una categoría. |
| Cliente → Cita | 1 a N | Un cliente puede tener muchas citas. |
| Estilista → Cita | 1 a N | Un estilista atiende muchas citas. |
| Estilista → Horario | 1 a N | Un estilista tiene varios horarios (uno por día o franja). |
| **Cita → DetalleCita** | **1 a N (maestro-detalle)** | Una cita tiene uno o más detalles; cada detalle pertenece a una sola cita. |
| Servicio → DetalleCita | 1 a N | Un servicio puede aparecer en muchos detalles. |
| Cita → Pago | 1 a N | Una cita se cobra con uno o más pagos. |

> La relación entre **Cita** y **Servicio** es de muchos a muchos. Se resuelve con la tabla intermedia **DetalleCita**, que además guarda la cantidad y el precio de cada servicio al reservar.

## 4. Cálculo de totales

```
DetalleCita.Subtotal = Cantidad × PrecioUnitario
Cita.Subtotal        = suma de los Subtotal de sus detalles
Cita.Isv             = Cita.Subtotal × 0.15
Cita.Total           = Cita.Subtotal + Cita.Isv
```
