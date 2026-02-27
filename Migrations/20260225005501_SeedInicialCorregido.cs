using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FluentAPI_EFCore10.Migrations
{
    /// <inheritdoc />
    public partial class SeedInicialCorregido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Promedio",
                schema: "Academico",
                table: "PerfilesAcademicos",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                schema: "Academico",
                table: "Estudiantes",
                type: "nvarchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(15)",
                oldUnicode: false,
                oldMaxLength: 15,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Calle",
                schema: "Academico",
                table: "Estudiantes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ciudad",
                schema: "Academico",
                table: "Estudiantes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Pais",
                schema: "Academico",
                table: "Estudiantes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                schema: "Academico",
                table: "Cursos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                schema: "Academico",
                table: "Cursos",
                columns: new[] { "Id", "Activo", "Descripcion", "DuracionHoras", "FechaCreacion", "Precio", "Titulo" },
                values: new object[,]
                {
                    { 1, true, "Fundamentos de ASP.NET Core, MVC, Razor y estructura de proyecto.", 25, new DateTime(2024, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 99.99m, "Introducción a ASP.NET Core" },
                    { 2, true, "Desarrollo web profesional ASP.NET MEV, Razor, etc.", 50, new DateTime(2024, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 199.99m, "ASP.NET MVC Avanzado" },
                    { 3, true, "Aprende a modelar bases de datos, relaciones y migraciones con EF Core.", 40, new DateTime(2024, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 149.99m, "Entity Framework Core desde Cero" },
                    { 4, true, "Domina consultas avanzadas, índices y optimización de rendimiento en SQL Server.", 35, new DateTime(2024, 6, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 129.99m, "SQL Server y Optimización de Consultas" },
                    { 5, true, "Implementa Clean Architecture, principios SOLID y buenas prácticas en proyectos reales.", 45, new DateTime(2024, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 179.99m, "Arquitectura Limpia en .NET" },
                    { 6, true, "Construye APIs profesionales con autenticación, autorización y documentación Swagger.", 30, new DateTime(2024, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 139.99m, "APIs RESTful con ASP.NET Core" }
                });

            migrationBuilder.InsertData(
                schema: "Academico",
                table: "Estudiantes",
                columns: new[] { "Id", "Edad", "Email", "FechaRegistro", "Nombre", "SitioWeb", "Telefono" },
                values: new object[,]
                {
                    { 1, 27, "juan.perez@mail.com", new DateTime(2024, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Juan Perez", "https://juanperez.dev", "+52 9982273604" },
                    { 2, 23, "maria.lopez@mail.com", new DateTime(2024, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "Maria Lopez", "https://marialopez.dev", "+52 9981457832" },
                    { 3, 29, "carlos.ramirez@mail.com", new DateTime(2024, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Carlos Ramirez", "https://carlosramirez.io", "+52 9983345678" },
                    { 4, 25, "fernanda.torres@mail.com", new DateTime(2024, 7, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fernanda Torres", "https://fernandatorres.com", "+52 9985567890" },
                    { 5, 31, "luis.hernandez@mail.com", new DateTime(2024, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Luis Hernandez", "https://luish.dev", "+52 9989981122" }
                });

            migrationBuilder.InsertData(
                schema: "Academico",
                table: "Inscripciones",
                columns: new[] { "CursoId", "EstudianteId", "Calificacion", "Estado", "FechaInscripcion" },
                values: new object[,]
                {
                    { 1, 1, 4.5m, "Activo", new DateTime(2024, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 1, 2, 4.8m, "Activo", new DateTime(2024, 6, 3, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, 3, 4.2m, "Activo", new DateTime(2024, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, 4, 4.9m, "Activo", new DateTime(2024, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, 5, 4.6m, "Activo", new DateTime(2024, 7, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Estudiantes_Nombre",
                schema: "Academico",
                table: "Estudiantes",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IX_Estudiantes_Nombre_Edad",
                schema: "Academico",
                table: "Estudiantes",
                columns: new[] { "Nombre", "Edad" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Cursos_Precio",
                schema: "Academico",
                table: "Cursos",
                sql: "[Precio] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Estudiantes_Nombre",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropIndex(
                name: "IX_Estudiantes_Nombre_Edad",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Cursos_Precio",
                schema: "Academico",
                table: "Cursos");

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Cursos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Cursos",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Inscripciones",
                keyColumns: new[] { "CursoId", "EstudianteId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Inscripciones",
                keyColumns: new[] { "CursoId", "EstudianteId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Inscripciones",
                keyColumns: new[] { "CursoId", "EstudianteId" },
                keyValues: new object[] { 2, 3 });

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Inscripciones",
                keyColumns: new[] { "CursoId", "EstudianteId" },
                keyValues: new object[] { 3, 4 });

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Inscripciones",
                keyColumns: new[] { "CursoId", "EstudianteId" },
                keyValues: new object[] { 4, 5 });

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Cursos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Cursos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Cursos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Cursos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Estudiantes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Estudiantes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Estudiantes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Estudiantes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "Academico",
                table: "Estudiantes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "Calle",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropColumn(
                name: "Ciudad",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropColumn(
                name: "Pais",
                schema: "Academico",
                table: "Estudiantes");

            migrationBuilder.DropColumn(
                name: "Activo",
                schema: "Academico",
                table: "Cursos");

            migrationBuilder.AlterColumn<decimal>(
                name: "Promedio",
                schema: "Academico",
                table: "PerfilesAcademicos",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2);

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                schema: "Academico",
                table: "Estudiantes",
                type: "varchar(15)",
                unicode: false,
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldUnicode: false,
                oldMaxLength: 20,
                oldNullable: true);
        }
    }
}
