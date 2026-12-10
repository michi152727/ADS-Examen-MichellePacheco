using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Salon_Backend.Datos.Migrations
{
    /// <inheritdoc />
    public partial class AgregaQuintaEstilista : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Estilistas",
                columns: new[] { "Id", "Activo", "Especialidad", "Nombre", "PorcentajeComision", "Telefono" },
                values: new object[] { 5, true, "Tratamientos capilares", "Andrea Molina", 35m, "9999-1005" });

            migrationBuilder.InsertData(
                table: "Horarios",
                columns: new[] { "Id", "DiaSemana", "EstilistaId", "HoraFin", "HoraInicio" },
                values: new object[,]
                {
                    { 25, "Monday", 5, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 26, "Tuesday", 5, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 27, "Wednesday", 5, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 28, "Thursday", 5, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 29, "Friday", 5, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) },
                    { 30, "Saturday", 5, new TimeSpan(0, 18, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Horarios",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Horarios",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Horarios",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Horarios",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Horarios",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Horarios",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Estilistas",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
