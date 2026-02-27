using FluentAPI_EFCore10.Models.Enums;

namespace FluentAPI_EFCore10.Models
{
    public class PerfilAcademico
    {
        public int Id { get; set; }
        public string Nivel { get; set; }
        public decimal Promedio { get; set; }
        //public NivelEducativo Nivel { get; set; }

        //FK Estudiante
        public int EstudianteId { get; set; }

        //prop de nav
        public Estudiante Estudiante { get; set; }
    }
}
