using System.ComponentModel.DataAnnotations;

namespace GestionExpedientesAcademicos.Models
{
    public class Alumno
    {
        [Key]
        public int AlumnoId { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Apellido { get; set; }

        public DateTime FechaNacimiento { get; set; }

        public string Grado { get; set; }

        public ICollection<Expediente>? Expedientes { get; set; }
    }
}