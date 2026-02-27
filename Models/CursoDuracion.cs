namespace FluentAPI_EFCore10.Models
{
    public class CursoDuracion
    {
        public int CursoId { get; set; }
        public string Curso { get; set; }
        public int DuracionHoras { get; set; }
        public int? TotalInscritos { get; set; }
    }
}
