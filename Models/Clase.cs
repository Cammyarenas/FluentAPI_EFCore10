namespace FluentAPI_EFCore10.Models
{
    public class Clase
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Contenido { get; set; }

        //FK
        public int CursoId { get; set; }
        public Curso Curso { get; set; }
    }
}
