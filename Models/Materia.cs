using System.ComponentModel.DataAnnotations;

namespace GestionExpedientesAcademicos.Models
{
    public class Materia
    {
        [Key]
        public int MateriaId { get; set; }

        [Required]
        public string NombreMateria { get; set; }

        public string Docente { get; set; }

        public ICollection<Expediente>? Expedientes { get; set; }
    }
}