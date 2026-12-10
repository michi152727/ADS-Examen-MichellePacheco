using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Salon_Backend.Datos.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CategoriasServicio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriasServicio", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    FechaNacimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notas = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Estilistas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Especialidad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    PorcentajeComision = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estilistas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Servicios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DuracionMinutos = table.Column<int>(type: "int", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    CategoriaServicioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servicios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Servicios_CategoriasServicio_CategoriaServicioId",
                        column: x => x.CategoriaServicioId,
                        principalTable: "CategoriasServicio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Citas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteId = table.Column<int>(type: "int", nullable: false),
                    EstilistaId = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HoraInicio = table.Column<TimeSpan>(type: "time", nullable: false),
                    HoraFin = table.Column<TimeSpan>(type: "time", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Isv = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Citas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Citas_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Citas_Estilistas_EstilistaId",
                        column: x => x.EstilistaId,
                        principalTable: "Estilistas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Horarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EstilistaId = table.Column<int>(type: "int", nullable: false),
                    DiaSemana = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    HoraInicio = table.Column<TimeSpan>(type: "time", nullable: false),
                    HoraFin = table.Column<TimeSpan>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Horarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Horarios_Estilistas_EstilistaId",
                        column: x => x.EstilistaId,
                        principalTable: "Estilistas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetallesCita",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CitaId = table.Column<int>(type: "int", nullable: false),
                    ServicioId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesCita", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetallesCita_Citas_CitaId",
                        column: x => x.CitaId,
                        principalTable: "Citas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetallesCita_Servicios_ServicioId",
                        column: x => x.ServicioId,
                        principalTable: "Servicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pagos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CitaId = table.Column<int>(type: "int", nullable: false),
                    Metodo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EsAnticipo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pagos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pagos_Citas_CitaId",
                        column: x => x.CitaId,
                        principalTable: "Citas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "CategoriasServicio",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Cabello" },
                    { 2, "Color" },
                    { 3, "Uñas" },
                    { 4, "Maquillaje" },
                    { 5, "Tratamientos" }
                });

            migrationBuilder.InsertData(
                table: "Clientes",
                columns: new[] { "Id", "Correo", "FechaNacimiento", "Nombre", "Notas", "Telefono" },
                values: new object[,]
                {
                    { 1, "ana.lopez@example.com", new DateTime(1990, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana López", "Prefiere productos sin fragancia", "9991-2001" },
                    { 2, "maria.gomez@example.com", new DateTime(1988, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "María Gómez", "", "9991-2002" },
                    { 3, "carlos.hernandez@example.com", new DateTime(1985, 11, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Carlos Hernández", "", "9991-2003" },
                    { 4, "laura.castillo@example.com", new DateTime(1995, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Laura Castillo", "", "9991-2004" },
                    { 5, "sofia.rivera@example.com", new DateTime(1992, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sofía Rivera", "", "9991-2005" },
                    { 6, "jorge.martinez@example.com", new DateTime(1980, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jorge Martínez", "", "9991-2006" }
                });

            migrationBuilder.InsertData(
                table: "Estilistas",
                columns: new[] { "Id", "Activo", "Especialidad", "Nombre", "PorcentajeComision", "Telefono" },
                values: new object[,]
                {
                    { 1, true, "Color y tratamientos", "Sofía Martínez", 40m, "9999-1001" },
                    { 2, true, "Cortes y peinados", "Camila Reyes", 40m, "9999-1002" },
                    { 3, true, "Uñas y maquillaje", "Daniela Flores", 35m, "9999-1003" },
                    { 4, true, "Color y balayage", "Valeria Núñez", 45m, "9999-1004" }
                });

            migrationBuilder.InsertData(
                table: "Citas",
                columns: new[] { "Id", "ClienteId", "Estado", "EstilistaId", "Fecha", "HoraFin", "HoraInicio", "Isv", "Observaciones", "Subtotal", "Total" },
                values: new object[,]
                {
                    { 1, 1, "Confirmada", 1, new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 11, 0, 0, 0), new TimeSpan(0, 9, 0, 0, 0), 225m, "", 1500m, 1725m },
                    { 2, 2, "Pendiente", 2, new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 11, 0, 0, 0), new TimeSpan(0, 10, 0, 0, 0), 90m, "", 600m, 690m },
                    { 3, 3, "Completada", 3, new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 15, 30, 0, 0), new TimeSpan(0, 14, 0, 0, 0), 202.50m, "", 1350m, 1552.50m },
                    { 4, 4, "Confirmada", 4, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 11, 30, 0, 0), new TimeSpan(0, 8, 0, 0, 0), 330m, "", 2200m, 2530m },
                    { 5, 5, "Pendiente", 1, new DateTime(2026, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 13, 30, 0, 0), new TimeSpan(0, 12, 0, 0, 0), 180m, "", 1200m, 1380m }
                });

            migrationBuilder.InsertData(
                table: "Horarios",
                columns: new[] { "Id", "DiaSemana", "EstilistaId", "HoraFin", "HoraInicio" },
                values: new object[,]
                {
                    { 1, "Monday", 1, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 2, "Tuesday", 1, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 3, "Wednesday", 1, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 4, "Thursday", 1, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 5, "Friday", 1, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 6, "Saturday", 1, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 7, "Monday", 2, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 8, "Tuesday", 2, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 9, "Wednesday", 2, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 10, "Thursday", 2, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 11, "Friday", 2, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 12, "Saturday", 2, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 13, "Monday", 3, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 14, "Tuesday", 3, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 15, "Wednesday", 3, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 16, "Thursday", 3, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 17, "Friday", 3, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 18, "Saturday", 3, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 19, "Monday", 4, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 20, "Tuesday", 4, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 21, "Wednesday", 4, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 22, "Thursday", 4, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 23, "Friday", 4, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 24, "Saturday", 4, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) }
                });

            migrationBuilder.InsertData(
                table: "Servicios",
                columns: new[] { "Id", "Activo", "CategoriaServicioId", "Descripcion", "DuracionMinutos", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, true, 1, "Lavado profesional", 30, "Lavado", 150m },
                    { 2, true, 1, "Corte para dama", 60, "Corte dama", 250m },
                    { 3, true, 1, "Corte para caballero", 45, "Corte caballero", 180m },
                    { 4, true, 1, "Corte infantil", 40, "Corte niño", 120m },
                    { 5, true, 1, "Peinado para ocasión especial", 60, "Peinado", 350m },
                    { 6, true, 2, "Decoloración profesional", 180, "Decoloración", 1200m },
                    { 7, true, 2, "Mechas con acabado californiano", 180, "Mechas californianas", 1800m },
                    { 8, true, 2, "Balayage personalizado", 210, "Balayage", 2200m },
                    { 9, true, 2, "Aplicación de tinte completo", 120, "Tinte completo", 900m },
                    { 10, true, 2, "Retoque de crecimiento", 90, "Retoque de raíz", 600m },
                    { 11, true, 5, "Tratamiento de keratina", 180, "Keratina", 1500m },
                    { 12, true, 5, "Hidratación profunda", 60, "Tratamiento hidratante", 600m },
                    { 13, true, 3, "Manicure tradicional", 45, "Manicure", 250m },
                    { 14, true, 3, "Pedicure tradicional", 60, "Pedicure", 300m },
                    { 15, true, 4, "Maquillaje social", 90, "Maquillaje", 800m }
                });

            migrationBuilder.InsertData(
                table: "DetallesCita",
                columns: new[] { "Id", "Cantidad", "CitaId", "PrecioUnitario", "ServicioId", "Subtotal" },
                values: new object[,]
                {
                    { 1, 1, 1, 1200m, 6, 1200m },
                    { 2, 2, 1, 150m, 1, 300m },
                    { 3, 1, 2, 600m, 12, 600m },
                    { 4, 1, 3, 250m, 13, 250m },
                    { 5, 1, 3, 300m, 14, 300m },
                    { 6, 1, 3, 800m, 15, 800m },
                    { 7, 1, 4, 2200m, 8, 2200m },
                    { 8, 1, 5, 250m, 2, 250m },
                    { 9, 1, 5, 350m, 5, 350m },
                    { 10, 1, 5, 600m, 12, 600m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Citas_ClienteId",
                table: "Citas",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_EstilistaId",
                table: "Citas",
                column: "EstilistaId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesCita_CitaId",
                table: "DetallesCita",
                column: "CitaId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesCita_ServicioId",
                table: "DetallesCita",
                column: "ServicioId");

            migrationBuilder.CreateIndex(
                name: "IX_Horarios_EstilistaId",
                table: "Horarios",
                column: "EstilistaId");

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_CitaId",
                table: "Pagos",
                column: "CitaId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Servicios_CategoriaServicioId",
                table: "Servicios",
                column: "CategoriaServicioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetallesCita");

            migrationBuilder.DropTable(
                name: "Horarios");

            migrationBuilder.DropTable(
                name: "Pagos");

            migrationBuilder.DropTable(
                name: "Servicios");

            migrationBuilder.DropTable(
                name: "Citas");

            migrationBuilder.DropTable(
                name: "CategoriasServicio");

            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "Estilistas");
        }
    }
}
