using System.ComponentModel.DataAnnotations;

namespace ExamEstudianteMvc.Models
{
	public class Estudiante
	{
		[Key]
		public int Idestudiante { get; set; }

		[Required(ErrorMessage = "El carnet es obligatorio")]
		[StringLength(6, ErrorMessage = "El carnet no puede tener más de 6 caracteres")]
		public string Carnet { get; set; }

		[Required(ErrorMessage = "El nombre es obligatorio")]
		[StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
		public string Nombre { get; set; }

		[Required(ErrorMessage = "El correo es obligatorio")]
		[EmailAddress(ErrorMessage = "Ingrese un correo válido")]
		public string Email { get; set; }

		[Required(ErrorMessage = "El teléfono es obligatorio")]
		[Phone(ErrorMessage = "Ingrese un número de teléfono válido")]
		public string Telefono { get; set; }

		[Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
		[DataType(DataType.Date)]
		public DateTime Fecha_nacimiento { get; set; }

		[Required(ErrorMessage = "La carrera es obligatoria")]
		[StringLength(50, ErrorMessage = "La carrera no puede exceder 50 caracteres")]
		public string Carrera_estudiante { get; set; }

		[Required(ErrorMessage = "La dirección es obligatoria")]
		[StringLength(50, ErrorMessage = "La dirección no puede exceder 50 caracteres")]
		public string Direccion { get; set; }

		[Required(ErrorMessage = "La ciudad es obligatoria")]
		[StringLength(25, ErrorMessage = "La ciudad no puede exceder 25 caracteres")]
		public string Ciudad { get; set; }

		[Required(ErrorMessage = "El departamento es obligatorio")]
		[StringLength(25, ErrorMessage = "El departamento no puede exceder 25 caracteres")]
		public string Departamento { get; set; }

		[Required(ErrorMessage = "Debe indicar si el estudiante está activo")]
		public bool Activo { get; set; }

		[Required(ErrorMessage = "La cuota asignada es obligatoria")]
		[Range(0, 99999, ErrorMessage = "La cuota debe estar entre 0 y 99,999")]
		public decimal Cuota_asignada { get; set; }

		[Required(ErrorMessage = "Debe indicar la cantidad de materias ganadas")]
		[Range(0, 100, ErrorMessage = "Las materias ganadas deben estar entre 0 y 100")]
		public int Materias_ganadas { get; set; }
	}
}