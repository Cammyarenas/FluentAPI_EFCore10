namespace FluentAPI_EFCore10.Models
{
    public class ReporteInscripciones
    {
        public int CursoId { get; set; }
        public string Curso { get; set; } = "";
        public int TotalInscritos { get; set; }

        public decimal? EdadPromedio { get; set; }  // ✅ o decimal
    }
}
