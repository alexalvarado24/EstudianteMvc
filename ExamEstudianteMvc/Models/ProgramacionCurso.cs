using System.ComponentModel.DataAnnotations;

namespace ExamEstudianteMvc.Models
{
    public class ProgramacionCursos
    {
        public int Idprogramacioncursos { get; set; }

        [Required]
        [StringLength(10)]
        public string Codigo_curso { get; set; }

        [Required]
        [StringLength(75)]
        public string Nombre_curso { get; set; }

        [Required]
        [StringLength(250)]
        public string Profesor_asignado { get; set; }

        [Required]
        [StringLength(1)]
        public string Edificio_asignado { get; set; }

        [Required]
        [Range(1, 100)]
        public int Numero_aula { get; set; }

        [Required]
        [Range(1, 200)]
        public int Capacidad_maxima { get; set; }
    }
}