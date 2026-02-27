using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FluentAPI_EFCore10.Models
{
    public class Estudiante
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="El nombre es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El nombre no debe exceder los 100 caracteres")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El email es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato de correo no es valido.")]
        public string Email { get; set; }
        public DateTime FechaRegistro { get; set; }


        public int Edad { get; set; }
        [Phone(ErrorMessage = "Numero de telefono no valido.")]
        public string Telefono { get; set; }
        public string SitioWeb { get; set; }


        //Rleacion 1:1
        public PerfilAcademico PerfilAcademico { get; set; }

        //Relacion N:N mediante Inscripcion
        public List<Inscripcion> Inscripciones { get; set; }

        public Direccion Direccion { get; set; }
        //public ContactoExtra ContactoExtra { get; set; }

    }

    [Owned]
    public class Direccion
    {
        public string Calle { get; set; }
        public string Ciudad { get; set; }
        public string Pais { get; set; }
    }

    //[Owned]
    //public class ContactoExtra
    //{
    //    public string LinkedIn { get; set; }
    //    public List<string> Habilidades { get; set; }
    //    public Preferencias Preferencias { get; set; }
    //}

    //[Owned]
    //public class Preferencias
    //{
    //    public bool RecibirEmails { get; set; }
    //    public string TemaOscuro { get; set; }
    //}
}
