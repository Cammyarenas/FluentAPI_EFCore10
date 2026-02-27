namespace FluentAPI_EFCore10.Models
{
    public class Inscripcion
    {
        //Deberian existir esas propiedades? No, esas prop no deben crearse en los modelos, solo deben existir en la tabla intermedia.
        public int EstudianteId { get; set; } //FK hacia Estudiante
        public int CursoId { get; set; } //FK hacia Curso

        public DateTime FechaInscripcion { get; set; }
        public string Estado { get; set; }
        public decimal? Calificacion { get; set; }

        //Prop de nav
        public Estudiante Estudiante { get; set; }
        public Curso Curso { get; set; }
    }
}
