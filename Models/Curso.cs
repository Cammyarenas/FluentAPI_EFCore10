using FluentAPI_EFCore10.Models.ValueObjects;

namespace FluentAPI_EFCore10.Models
{
    public class Curso
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public int DuracionHoras { get; set; }
        public RangoEdad RangoRecomendado { get; set; }

        //Propiedas nuevas
        public decimal Precio { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int NumeroInscripciones { get; set; }
        public byte[] RowVersion { get; set; } //Para control de concurrencia

        public bool Activo { get; set; } = true;

        //Rel 1:N
        public List<Clase> Clases { get; set; }

        //Relacion N:N mediante Inscripcion
        public List<Inscripcion> Inscripciones { get; set; }
    }
}
