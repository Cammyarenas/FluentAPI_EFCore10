using FluentAPI_EFCore10.Datos;
using FluentAPI_EFCore10.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FluentAPI_EFCore10.Controllers
{
    public class EstudiantesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EstudiantesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Estudiantes
        public async Task<IActionResult> Index(string busqueda)
        {
            var estudiantes = _context.Estudiantes.AsQueryable();

            if (!string.IsNullOrEmpty(busqueda))
            {
                estudiantes = estudiantes
                    .Where(e => e.Nombre.Contains(busqueda) || e.Email.Contains(busqueda));
            }

            return View(await estudiantes
                .OrderBy(e => e.Nombre)
                .AsNoTracking()
                .ToListAsync());
        }

        // GET: Estudiantes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var estudiante = await _context.Estudiantes
                .Include(e => e.PerfilAcademico)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (estudiante == null) return NotFound();

            return View(estudiante);
        }

        // GET: Estudiantes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Estudiantes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Estudiante estudiante)
        {
            if (ModelState.IsValid)
            {
                _context.Add(estudiante);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(estudiante);
        }

        // GET: Estudiantes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null) return NotFound();

            return View(estudiante);
        }

        //// POST: Estudiantes/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, Estudiante estudiante)
        //{
        //    if (id != estudiante.Id) return NotFound();

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _context.Update(estudiante);
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!_context.Estudiantes.Any(e => e.Id == id))
        //                return NotFound();
        //            else
        //                throw;
        //        }
        //        return RedirectToAction(nameof(Index));
        //    }

        //    return View(estudiante);
        //}

        // GET: Estudiantes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var estudiante = await _context.Estudiantes
                .FirstOrDefaultAsync(m => m.Id == id);

            if (estudiante == null) return NotFound();

            return View(estudiante);
        }

        // POST: Estudiantes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante != null)
            {
                _context.Estudiantes.Remove(estudiante);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        //Ejecucion diferida o deferred execution
        public async Task<IActionResult> EjecucionDiferida()
        {
            //Consulta diferida aun no se ejecuta en la base de datos
            var consulta = _context.Estudiantes
            .Where(e => e.Edad > 20)
            .OrderBy(e => e.Nombre);

            //No hay SQL ejecutado 
            Console.WriteLine("La consulta fue construida pero no ejecutada.");

            //Se ejecuta aqui al llamar ToListAsync
            var lista = await consulta.ToListAsync();

            Console.WriteLine($"Se ejecuto la consulta y se obtuvieron {lista.Count} registros.");

            return View(lista);
        }

        //IEnumerable Ejemplo

        public async Task<IActionResult> IEnumerableEjemplo()
        {
            // Aquí la consulta se ejecuta en la base de datos (IQueryable)
            var query = _context.Estudiantes
                .Where(e => e.Edad >= 18);

            // Al llamar ToList() traemos los datos a memoria
            IEnumerable<Estudiante> lista = await query.ToListAsync();

            // A partir de aquí, los filtros son en memoria
            var mayoresDe30 = lista.Where(e => e.Edad > 30).ToList();

            Console.WriteLine($"Total en BD: {lista.Count()} - Mayoeres de 30: {mayoresDe30.Count()}");

            return View(mayoresDe30);

            //var lista = _context.Estudiantes.ToList();
            //var filtrados = lista.Where(e => e.Edad > 25); // Esto ya no toca la base de datos
        }

        //IQueryable<T>
        public async Task<IActionResult> IQueryableEjemplo(string? busqueda, int? edadMinima)
        {
            // Base de consulta (aún sin ejecutar)
            IQueryable<Estudiante> consulta = _context.Estudiantes;

            // Agregamos filtros dinámicos (sin ejecutar)
            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                consulta = consulta.Where(e => e.Nombre.Contains(busqueda));
            }

            if (edadMinima.HasValue)
            {
                consulta = consulta.Where(e => e.Edad >= edadMinima.Value);
            }

            // Solo ahora se ejecuta con ToListAsync
            var resultado = await consulta
                .OrderBy(e => e.Nombre)
                .ToListAsync();

            return View(resultado);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Estudiante estudiante)
        {
            if (id != estudiante.Id) return NotFound();

            if (ModelState.IsValid)
            {
                // Adjunta la entidad al contexto sin marcarla como modificada
                _context.Attach(estudiante);

                // Indica que solo ciertas propiedades fueron modificadas
                _context.Entry(estudiante).Property(e => e.Nombre).IsModified = true;
                _context.Entry(estudiante).Property(e => e.Email).IsModified = true;
                _context.Entry(estudiante).Property(e => e.Telefono).IsModified = true;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(estudiante);
        }

        //El seguimiento de cambios (Change Tracker).
        public async Task<IActionResult> ChangeTrackerDemo()
        {
            //Cargamos un estudiante existente
            var estudiante = await _context.Estudiantes.FirstAsync();
            System.Diagnostics.Debug.WriteLine($"Estado inicial: {_context.Entry(estudiante).State}");

            //Modificamos una propiedad
            estudiante.Nombre = "Juan Pérez (Actualizado)";
            System.Diagnostics.Debug.WriteLine($"Después del cambio: {_context.Entry(estudiante).State}");

            //Mostramos los valores antiguos y nuevos
            var entry = _context.Entry(estudiante);
            System.Diagnostics.Debug.WriteLine($"Valor origial: {entry.OriginalValues["Nombre"]}");
            System.Diagnostics.Debug.WriteLine($"Valor actual: {entry.CurrentValues["Nombre"]}");

            //Guardar los cambios
            await _context.SaveChangesAsync();
            System.Diagnostics.Debug.WriteLine($"Después de guarear: {_context.Entry(estudiante).State}");

            return Content("Revisa la ventana de salida para ver el seguimiento de cambios.");
        }

        //El seguimiento de cambios (Change Tracker). Otro ejemplo con varios estados
        public async Task<IActionResult> EstadosVariados()
        {
            //Cargamos un estudiante existente
            var nuevo = new Estudiante { Nombre = "Nuevo Estudiante", Email = "nuevo@gmail.com", Edad = 20 };
            var existente = await _context.Estudiantes.FirstAsync();

            _context.Add(nuevo); //Estado Added
            existente.Nombre = "Editado"; //Estado Modified
            _context.Remove(existente); //Estado Deleted

            foreach (var entry in _context.ChangeTracker.Entries<Estudiante>())
            {
                System.Diagnostics.Debug.WriteLine($"Entidad: {entry.Entity.Nombre}, Estado: {entry.State}");
            }

            return Content("Ver estados en la ventana de salida");


        }

            //Procedimientos almacenados
            //Inserción
            public IActionResult Crear()
            {
                return View();
            }

            // POST: EstudiantesSP/Crear
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Crear(Estudiante estudiante)
            {
                if (ModelState.IsValid)
                {
                    _context.Database.ExecuteSqlInterpolated($@"
                        EXEC sp_InsertarEstudiante
                            {estudiante.Nombre},
                            {estudiante.Email},
                            {estudiante.Edad},
                            {estudiante.Telefono},
                            {DateTime.Now}
                    ");


                    return RedirectToAction(nameof(Index));
                }

                return View(estudiante);
            }

            // GET: EstudiantesSP/Editar/5
            //Actualización
            public IActionResult Editar(int id)
            {
                var estudiante = _context.Estudiantes.Find(id);
                if (estudiante == null)
                    return NotFound();

                return View(estudiante);
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Editar(int id, Estudiante estudiante)
            {
                if (id != estudiante.Id)
                    return NotFound();


                if (ModelState.IsValid)
                {
                    _context.Database.ExecuteSqlInterpolated($@"
                        EXEC sp_ActualizarEstudiante
                            {estudiante.Id},
                            {estudiante.Nombre},
                            {estudiante.Email},
                            {estudiante.Edad},
                            {estudiante.Telefono}
                    ");


                    return RedirectToAction(nameof(Index));
                }

                return View(estudiante);
            }
        }
}
