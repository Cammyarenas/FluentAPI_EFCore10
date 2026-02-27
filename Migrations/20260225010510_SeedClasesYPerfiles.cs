using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FluentAPI_EFCore10.Migrations
{
    /// <inheritdoc />
    public partial class SeedClasesYPerfiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Nivel",
                schema: "Academico",
                table: "PerfilesAcademicos",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Titulo",
                schema: "Academico",
                table: "Clases",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Contenido",
                schema: "Academico",
                table: "Clases",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.InsertData(
                schema: "Academico",
                table: "Clases",
                columns: new[] { "Id", "Contenido", "CursoId", "Titulo" },
                values: new object[,]
                {
                    { 1, "Presentación del curso, estructura del proyecto y configuración inicial del entorno.", 1, "Introducción al Framework" },
                    { 2, "Creación de controladores, acciones y configuración de rutas en ASP.NET Core.", 1, "Controladores y Rutas" },
                    { 3, "Configuración de Entity Framework Core y conexión a SQL Server.", 2, "Configuración de DbContext" },
                    { 4, "Definición de relaciones uno a muchos y muchos a muchos usando Fluent API.", 2, "Relaciones y Claves Foráneas" },
                    { 5, "Uso de JOIN, GROUP BY y subconsultas para optimización de consultas.", 3, "Consultas Avanzadas en SQL" },
                    { 6, "Creación de índices, análisis de planes de ejecución y mejoras de performance.", 3, "Índices y Rendimiento" },
                    { 7, "Aplicación de los principios SOLID en proyectos .NET.", 4, "Principios SOLID" },
                    { 8, "Separación de responsabilidades y estructura limpia del proyecto.", 4, "Arquitectura por Capas" },
                    { 9, "Construcción de endpoints, uso de DTOs y validaciones.", 5, "Creación de APIs REST" },
                    { 10, "Implementación de JWT y control de acceso en APIs.", 6, "Autenticación y Autorización" }
                });

            migrationBuilder.InsertData(
                schema: "Academico",
                table: "PerfilesAcademicos",
                columns: new[] { "Id", "EstudianteId", "Nivel", "Promedio" },
                values: new object[,]
                {
                    { 1, 1, "Licenciatura", 4.6m },
                    { 2, 2, "Licenciatura", 4.8m },
                    { 3, 3, "Maestría", 4.4m },
                    { 4, 4, "Doctorado", 4.9m },
                    { 5, 5, "Licenciatura", 4.7m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Clases",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "PerfilesAcademicos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "PerfilesAcademicos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "PerfilesAcademicos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "PerfilesAcademicos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "PerfilesAcademicos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.AlterColumn<string>(
                name: "Nivel",
                schema: "Academico",
                table: "PerfilesAcademicos",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Titulo",
                schema: "Academico",
                table: "Clases",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Contenido",
                schema: "Academico",
                table: "Clases",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);
        }
    }
}
