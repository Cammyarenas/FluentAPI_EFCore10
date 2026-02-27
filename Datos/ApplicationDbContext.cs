using Microsoft.EntityFrameworkCore;
using FluentAPI_EFCore10.Models;
using FluentAPI_EFCore10.Models.ValueObjects;

namespace FluentAPI_EFCore10.Datos
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        

        //DbSet por cada entidad
        public DbSet<Estudiante> Estudiantes {  get; set; } 
        public DbSet<Curso> Cursos {  get; set; }
        public DbSet<PerfilAcademico> PerfilesAcademicos {  get; set; }
        public DbSet<Clase> Clases {  get; set; }
        public DbSet<Inscripcion> Inscripciones {  get; set; }
        public DbSet<ReporteInscripciones> ReporteInscripciones {  get; set; }
        public DbSet<CursoDuracion> CursosDuracion {  get; set; }


        //Aqui va el metodo OnModelCreating
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Se va a usar el modelbuilder para todo con entity.Property
            //Aqui van las configuraciones
            //Configuracion Estudiante
            modelBuilder.Entity<Estudiante>(entity =>
            {
                entity.ToTable("Estudiantes", "Academico");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100);

                //Indice simple (busquedas por nombre)
                entity.HasIndex(e => e.Nombre)
                    .HasDatabaseName("IX_Estudiantes_Nombre");

                entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(150);

                //Validar que es un correo 
                entity.ToTable(tb =>
                {
                    tb.HasCheckConstraint("CK_Estudiantes_Email", "[Email] LIKE '%_@_%._%'");
                });

                //Validar HTTP
                entity.ToTable(tb =>
                {
                    tb.HasCheckConstraint("CK_Estudiantes_SitioWeb", "[SitioWeb] LIKE 'http%'");
                });

                //Indice unico en Email (no posible con D.A.)
                // Indice unico (evita duplicados)
                entity.HasIndex(e => e.Email)
                    .IsUnique()
                    .HasDatabaseName("IX_Estudiantes_Email");

                entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("GETDATE()");

                //Indice Compuesto (varias columnas)
                entity.HasIndex(e => new { e.Nombre, e.Edad })
                    .HasDatabaseName("IX_Estudiantes_Nombre_Edad");

                //Nuevas propiedades
                //Telefono: solo numeros y longitud.
                entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnType("nvarchar(20)");

                //Validar que el telefono solo contenga numeros 
                entity.ToTable(tb =>
                {
                    tb.HasCheckConstraint("CK_Estudiantes_Telefono", "[Telefono] >= 0");
                });

                //Edad con rango permitido
                entity.ToTable(tb =>
                {
                    tb.HasCheckConstraint("CK_Estudiantes_Edad", "[Edad] BETWEEN 18 AND 100");
                    /*
                     * ALTER TABLE [Estudiantes]
                     * ADD CONSTRAINT [CK_Estudiantes_Edad]
                     * CHECK ([EDAD] BETWEEN 18 AND 100)
                     */
                });

                //entity.ToTable(tb =>
                //{
                //    tb.HasCheckConstraint("CK_Estudiantes_EdadPositiva", "[Edad] >= 0");
                //});

                //Propiedad "owned"
                entity.OwnsOne(e => e.Direccion, dir =>
                {
                    dir.Property(d => d.Calle).HasMaxLength(100).HasColumnName("Calle");
                    dir.Property(d => d.Ciudad).HasMaxLength(50).HasColumnName("Ciudad");
                    dir.Property(d => d.Pais).HasMaxLength(50).HasColumnName("Pais")
                        .IsRequired()
                        .HasMaxLength(50);
                });

                //    //Mapeo JSON: toda la clase ContactoExtra va en una sola columna
                //    entity.OwnsOne(e => e.ContactoExtra, json =>
                //    {
                //        json.ToJson(); //convierte el objeto en JSON

                //        /*
                //         * {
                //              "LinkedIn": "https://linkedin.com/in/juanperez",
                //              "Habilidades": ["C#", "ASP.NET", "Blazor"],
                //              "Preferencias": { "RecibirEmails": true, "TemaOscuro": "Sí" }
                //            }
                //         * */
                //    });
                //});

            });

                //Configuracion Curso
                modelBuilder.Entity<Curso>(entity =>
                {
                    entity.ToTable("Cursos", "Academico");

                    entity.HasKey(c => c.Id);

                    entity.Property(c => c.Titulo)
                    .IsRequired()
                    .HasMaxLength(120);

                    entity.Property(c => c.Titulo)
                    .HasColumnType("text");

                    entity.Property(c => c.DuracionHoras)
                    .HasDefaultValue(1); //Valor por defecto

                    //Nuevas propiedades en Entidad Curso
                    //Precio con precision
                    entity.Property(c => c.Precio)
                    .HasColumnType("decimal(10,2)")
                    .HasDefaultValue(0);

                    //Fecha de creacion con valor generado en SQL
                    entity.Property(c => c.FechaCreacion)
                    .HasDefaultValueSql("GETDATE()");

                    //Col calculada (# de inscripciones)
                    //entity.Property(c => c.NumeroInscripciones)
                    //.HasComputedColumnSql(
                    //    "(SELECT COUNT(*) FROM Academico.Inscripciones i WHERE i.CursoId = Id)",
                    //    stored: true
                    //    );

                    entity.Ignore(c => c.NumeroInscripciones);

                    //Token de concurrencia (RowVersion)
                    entity.Property(c => c.RowVersion)
                    .IsRowVersion()
                    .IsConcurrencyToken();

                    //Filtro global: solo los cursos activos.
                    //Solo traera cursos donde Activo = true  si var cursos = await _context.Cursos.ToListAsync();
                    entity.HasQueryFilter(c => c.Activo == true);

                    //Si lo necesitara ignorar, .IgnoreQueryFilters

                    entity.ToTable(tb =>
                    {
                        tb.HasCheckConstraint("CK_Cursos_Precio", "[Precio] >= 0");
                    });

                    //Configuracion
                    entity.Property(c => c.RangoRecomendado)
                    .HasConversion(
                        v => v.ToString(),
                        v => RangoEdad.Parse(v))
                    .HasMaxLength(20)
                    .HasColumnName("RangoEdad")
                    .IsUnicode(false);

                });




                //Configuracion PerfilAcademico
                modelBuilder.Entity<PerfilAcademico>(entity =>
                {
                    entity.ToTable("PerfilesAcademicos", "Academico");

                    entity.HasKey(c => c.Id);

                    entity.Property(p => p.Nivel)
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasConversion<string>();

                    entity.Property(p => p.Promedio)
                        .HasPrecision(5, 2); //999.99 maximo



                    entity.HasOne(p => p.Estudiante)
                    .WithOne(e => e.PerfilAcademico)
                    .HasForeignKey<PerfilAcademico>(p => p.EstudianteId)
                    .OnDelete(DeleteBehavior.Cascade);

                });

                //Configuracion Clase
                modelBuilder.Entity<Clase>(entity =>
                {
                    entity.ToTable("Clases", "Academico");

                    entity.HasKey(c => c.Id);

                    entity.Property(c => c.Titulo)
                        .IsRequired()
                        .HasMaxLength(100);

                    entity.Property(c => c.Contenido)
                        .HasMaxLength(1000);

                    entity.HasOne(c => c.Curso)
                    .WithMany(curso => curso.Clases)
                    .HasForeignKey(c => c.CursoId)
                    .OnDelete(DeleteBehavior.Cascade);

                });

                //Config Fluente API automatica para rel N:N
                //No se puede personalizar :(
                //modelBuilder.Entity<Estudiante>()
                //    .HasMany(e => e.Cursos)
                //    .WithMany(c => c.Estudiantes)
                //    .UsingEntity(j => j.ToTable("Inscripciones", "Academico"));

                //Configuracion personalizada para relacion N:N (Manual)
                modelBuilder.Entity<Inscripcion>(entity =>
                {
                    entity.ToTable("Inscripciones", "Academico");

                    //Clave compuesta
                    entity.HasKey(i => new { i.EstudianteId, i.CursoId });

                    entity.Property(i => i.EstudianteId).ValueGeneratedNever();
                    entity.Property(i => i.CursoId).ValueGeneratedNever();

                    //Relaciones 
                    entity.HasOne(i => i.Estudiante)
                    .WithMany(e => e.Inscripciones)
                    .HasForeignKey(i => i.EstudianteId)
                    .OnDelete(DeleteBehavior.Cascade);

                    entity.HasOne(i => i.Curso)
                    .WithMany(e => e.Inscripciones)
                    .HasForeignKey(i => i.CursoId)
                    .OnDelete(DeleteBehavior.Cascade);

                    //Propiedades Adicionales
                    entity.Property(i => i.FechaInscripcion)
                        .HasDefaultValueSql("GETDATE()");

                    entity.Property(c => c.Estado)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue("Activo");

                    entity.Property(c => c.Calificacion)
                    .HasPrecision(5, 2);
                });

                //Llamar a la siembra de datos
                SeedData(modelBuilder);

                //Mapear Vista SQL vw_ReporteInscripciones
                // Mapeo de la vista SQL
                modelBuilder.Entity<ReporteInscripciones>(entity =>
                {
                    entity.HasNoKey(); //No tiene clave primaria
                    entity.ToView("vw_ReporteInscripciones"); // nombre de la vista
                });

                //Para el procedimiento almacenado
                modelBuilder.Entity<ReporteInscripciones>(entity =>
                {
                    entity.HasNoKey(); //No tiene clave primaria
                    entity.ToSqlQuery("sp_ObtenerCursosConInscritos"); // nombre del Stored Procedure
                });

                //Para el procedimiento almacenado con parámetros
                modelBuilder.Entity<CursoDuracion>(entity =>
                {
                    entity.HasNoKey(); //No tiene clave primaria
                    // Mapeo a procedimiento opcional (solo informativo)
                    entity.ToView(null); // Indica que no hay tabla física asociada
                });


        }

        //La siembra de datos
        private static void SeedData(ModelBuilder modelBuilder)
        {
            //Insertar el codigo de la siembra de datos (Data Seeding)
            modelBuilder.Entity<Estudiante>().HasData(
                
                new Estudiante
                {
                    Id = 1,
                    Nombre = "Juan Perez",
                    Email = "juan.perez@mail.com",
                    FechaRegistro = new DateTime(2024, 4, 12),
                    Edad = 27,
                    Telefono = "+52 9982273604",
                    SitioWeb = "https://juanperez.dev",
                    //ContactoExtra = new ContactoExtra
                    //{
                    //    LinkedIn = "https://linkedin.com/in/juanperez",
                    //    Habilidades = new List<string> { "C#", "EF Core", "API REST" },
                    //    Preferencias = new Preferencias { RecibirEmails = true, TemaOscuro = "Sí" }
                    //}
                },
                new Estudiante
                {
                    Id = 2,
                    Nombre = "Maria Lopez",
                    Email = "maria.lopez@mail.com",
                    FechaRegistro = new DateTime(2024, 5, 3),
                    Edad = 23,
                    Telefono = "+52 9981457832",
                    SitioWeb = "https://marialopez.dev"
                },

                new Estudiante
                {
                    Id = 3,
                    Nombre = "Carlos Ramirez",
                    Email = "carlos.ramirez@mail.com",
                    FechaRegistro = new DateTime(2024, 6, 18),
                    Edad = 29,
                    Telefono = "+52 9983345678",
                    SitioWeb = "https://carlosramirez.io"
                },

                new Estudiante
                {
                    Id = 4,
                    Nombre = "Fernanda Torres",
                    Email = "fernanda.torres@mail.com",
                    FechaRegistro = new DateTime(2024, 7, 9),
                    Edad = 25,
                    Telefono = "+52 9985567890",
                    SitioWeb = "https://fernandatorres.com"
                },

                new Estudiante
                {
                    Id = 5,
                    Nombre = "Luis Hernandez",
                    Email = "luis.hernandez@mail.com",
                    FechaRegistro = new DateTime(2024, 8, 1),
                    Edad = 31,
                    Telefono = "+52 9989981122",
                    SitioWeb = "https://luish.dev"
                }

            );

            modelBuilder.Entity<Curso>().HasData(

                new Curso
                {
                    Id = 1,
                    Titulo = "Introducción a ASP.NET Core",
                    Descripcion = "Fundamentos de ASP.NET Core, MVC, Razor y estructura de proyecto.",
                    DuracionHoras = 25,
                    Precio = 99.99m,
                    FechaCreacion = new DateTime(2024, 3, 20),
                    NumeroInscripciones = 0,
                    Activo = true
                },
                new Curso
                {
                    Id = 2,
                    Titulo = "ASP.NET MVC Avanzado",
                    Descripcion = "Desarrollo web profesional ASP.NET MEV, Razor, etc.",
                    DuracionHoras = 50,
                    Precio = 199.99m,
                    FechaCreacion = new DateTime(2024, 4, 10),
                    NumeroInscripciones = 0,
                    Activo = true
                },
                new Curso
                {
                    Id = 3,
                    Titulo = "Entity Framework Core desde Cero",
                    Descripcion = "Aprende a modelar bases de datos, relaciones y migraciones con EF Core.",
                    DuracionHoras = 40,
                    Precio = 149.99m,
                    FechaCreacion = new DateTime(2024, 5, 5),
                    NumeroInscripciones = 0,
                    Activo = true
                },

                new Curso
                {
                    Id = 4,
                    Titulo = "SQL Server y Optimización de Consultas",
                    Descripcion = "Domina consultas avanzadas, índices y optimización de rendimiento en SQL Server.",
                    DuracionHoras = 35,
                    Precio = 129.99m,
                    FechaCreacion = new DateTime(2024, 6, 12),
                    NumeroInscripciones = 0,
                    Activo = true
                },

                new Curso
                {
                    Id = 5,
                    Titulo = "Arquitectura Limpia en .NET",
                    Descripcion = "Implementa Clean Architecture, principios SOLID y buenas prácticas en proyectos reales.",
                    DuracionHoras = 45,
                    Precio = 179.99m,
                    FechaCreacion = new DateTime(2024, 7, 20),
                    NumeroInscripciones = 0,
                    Activo = true
                },

                new Curso
                {
                    Id = 6,
                    Titulo = "APIs RESTful con ASP.NET Core",
                    Descripcion = "Construye APIs profesionales con autenticación, autorización y documentación Swagger.",
                    DuracionHoras = 30,
                    Precio = 139.99m,
                    FechaCreacion = new DateTime(2024, 8, 8),
                    NumeroInscripciones = 0,
                    Activo = true
                }
            );

            modelBuilder.Entity<Inscripcion>().HasData(
                new Inscripcion
                {
                    EstudianteId = 1,
                    CursoId = 1,
                    FechaInscripcion = new DateTime(2024, 6, 1),
                    Estado = "Activo",
                    Calificacion = 4.5m
                },
                new Inscripcion
                {
                    EstudianteId = 2,
                    CursoId = 1,
                    FechaInscripcion = new DateTime(2024, 6, 3),
                    Estado = "Activo",
                    Calificacion = 4.8m
                },

                new Inscripcion
                {
                    EstudianteId = 3,
                    CursoId = 2,
                    FechaInscripcion = new DateTime(2024, 6, 10),
                    Estado = "Activo",
                    Calificacion = 4.2m
                },

                new Inscripcion
                {
                    EstudianteId = 4,
                    CursoId = 3,
                    FechaInscripcion = new DateTime(2024, 7, 5),
                    Estado = "Activo",
                    Calificacion = 4.9m
                },

                new Inscripcion
                {
                    EstudianteId = 5,
                    CursoId = 4,
                    FechaInscripcion = new DateTime(2024, 7, 18),
                    Estado = "Activo",
                    Calificacion = 4.6m
                }

            );
            modelBuilder.Entity<Clase>().HasData(
                new Clase
                {
                    Id = 1,
                    Titulo = "Introducción al Framework",
                    Contenido = "Presentación del curso, estructura del proyecto y configuración inicial del entorno.",
                    CursoId = 1
                },

                new Clase
                {
                    Id = 2,
                    Titulo = "Controladores y Rutas",
                    Contenido = "Creación de controladores, acciones y configuración de rutas en ASP.NET Core.",
                    CursoId = 1
                },

                new Clase
                {
                    Id = 3,
                    Titulo = "Configuración de DbContext",
                    Contenido = "Configuración de Entity Framework Core y conexión a SQL Server.",
                    CursoId = 2
                },

                new Clase
                {
                    Id = 4,
                    Titulo = "Relaciones y Claves Foráneas",
                    Contenido = "Definición de relaciones uno a muchos y muchos a muchos usando Fluent API.",
                    CursoId = 2
                },

                new Clase
                {
                    Id = 5,
                    Titulo = "Consultas Avanzadas en SQL",
                    Contenido = "Uso de JOIN, GROUP BY y subconsultas para optimización de consultas.",
                    CursoId = 3
                },

                new Clase
                {
                    Id = 6,
                    Titulo = "Índices y Rendimiento",
                    Contenido = "Creación de índices, análisis de planes de ejecución y mejoras de performance.",
                    CursoId = 3
                },

                new Clase
                {
                    Id = 7,
                    Titulo = "Principios SOLID",
                    Contenido = "Aplicación de los principios SOLID en proyectos .NET.",
                    CursoId = 4
                },

                new Clase
                {
                    Id = 8,
                    Titulo = "Arquitectura por Capas",
                    Contenido = "Separación de responsabilidades y estructura limpia del proyecto.",
                    CursoId = 4
                },

                new Clase
                {
                    Id = 9,
                    Titulo = "Creación de APIs REST",
                    Contenido = "Construcción de endpoints, uso de DTOs y validaciones.",
                    CursoId = 5
                },

                new Clase
                {
                    Id = 10,
                    Titulo = "Autenticación y Autorización",
                    Contenido = "Implementación de JWT y control de acceso en APIs.",
                    CursoId = 6
                }
            );
            modelBuilder.Entity<PerfilAcademico>().HasData(
                new PerfilAcademico
                {
                    Id = 1,
                    Nivel = "Licenciatura",
                    Promedio = 4.6m,
                    EstudianteId = 1
                },

                new PerfilAcademico
                {
                    Id = 2,
                    Nivel = "Licenciatura",
                    Promedio = 4.8m,
                    EstudianteId = 2
                },

                new PerfilAcademico
                {
                    Id = 3,
                    Nivel = "Maestría",
                    Promedio = 4.4m,
                    EstudianteId = 3
                },

                new PerfilAcademico
                {
                    Id = 4,
                    Nivel = "Doctorado",
                    Promedio = 4.9m,
                    EstudianteId = 4
                },

                new PerfilAcademico
                {
                    Id = 5,
                    Nivel = "Licenciatura",
                    Promedio = 4.7m,
                    EstudianteId = 5
                }
                );


        }
    }
}
