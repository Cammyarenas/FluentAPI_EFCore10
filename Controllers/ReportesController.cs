using FluentAPI_EFCore10.Datos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FluentAPI_EFCore10.Controllers
{
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Reportes/Inscripciones - VISTA
        public IActionResult Inscripciones()
        {
            var datos = _context.ReporteInscripciones.ToList();
            return View(datos);
        }

        // GET: /Reportes/Inscripciones - Stored Procedure
        public IActionResult Procedimiento()
        {
            var datos = _context.ReporteInscripciones.ToList();
            return View(datos);
        }

        // GET: /Reportes/Inscripciones - Stored Procedure con parámetros
        public IActionResult CursosPorDuracion(int? horas)
        {
            int minimo = horas ?? 30; //valor predeterminado
            var resultados = _context.CursosDuracion
                .FromSqlInterpolated($"EXEC sp_ObtenerCursosPorDuracion {minimo}")
                .ToList();

            ViewBag.HorasMinimas = minimo;
            return View(resultados);
        }
    }
}
