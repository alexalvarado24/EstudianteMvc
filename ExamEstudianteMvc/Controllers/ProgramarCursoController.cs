using ExamEstudianteMvc.Data;
using ExamEstudianteMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ExamEstudianteMvc.Controllers
{
	public class ProgramarCursoController : Controller
	{
		private readonly Conexion _conexion;

		public ProgramarCursoController(Conexion conexion)
		{
			_conexion = conexion;
		}

		// INDEX
		public IActionResult Index()
		{
			List<ProgramacionCursos> lista = new List<ProgramacionCursos>();

			using (SqlConnection conn = _conexion.GetConnection())
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("SELECT * FROM Programacioncursos", conn);
				SqlDataReader reader = cmd.ExecuteReader();

				while (reader.Read())
				{
					lista.Add(new ProgramacionCursos
					{
						Idprogramacioncursos = Convert.ToInt32(reader["Idprogramacioncursos"]),
						Codigo_curso = reader["Codigo_curso"].ToString(),
						Nombre_curso = reader["Nombre_curso"].ToString(),
						Profesor_asignado = reader["Profesor_asignado"].ToString(),
						Edificio_asignado = reader["Edificio_asignado"].ToString(),
						Numero_aula = Convert.ToInt32(reader["Numero_aula"]),
						Capacidad_maxima = Convert.ToInt32(reader["Capacidad_maxima"])
					});
				}
			}

			return View(lista);
		}
		// DETAILS
		public IActionResult Details(int id)
		{
			ProgramacionCursos curso = new ProgramacionCursos();

			using (SqlConnection conn = _conexion.GetConnection())
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand(
					"SELECT * FROM Programacioncursos WHERE Idprogramacioncursos = @Id", conn);

				cmd.Parameters.AddWithValue("@Id", id);
				SqlDataReader reader = cmd.ExecuteReader();

				if (reader.Read())
				{
					curso.Idprogramacioncursos = Convert.ToInt32(reader["Idprogramacioncursos"]);
					curso.Codigo_curso = reader["Codigo_curso"].ToString();
					curso.Nombre_curso = reader["Nombre_curso"].ToString();
					curso.Profesor_asignado = reader["Profesor_asignado"].ToString();
					curso.Edificio_asignado = reader["Edificio_asignado"].ToString();	
					curso.Numero_aula = Convert.ToInt32(reader["Numero_aula"]);
					curso.Capacidad_maxima = Convert.ToInt32(reader["Capacidad_maxima"]);
				}
			}

			return View(curso);
		}

		// CREATE GET
		public IActionResult Create()
		{
			return View();
		}

		// CREATE POST
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Create(ProgramacionCursos curso)
		{
			if (ModelState.IsValid)
			{
				using (SqlConnection conn = _conexion.GetConnection())
				{
					conn.Open();
					SqlCommand cmd = new SqlCommand(@"
                        INSERT INTO Programacioncursos
                        (Codigo_curso, Nombre_curso, Profesor_asignado, Edificio_asignado, Numero_aula, Capacidad_maxima)
                        VALUES (@Codigo, @Nombre, @Profesor, @Edificio, @Aula, @Capacidad)", conn);

					cmd.Parameters.AddWithValue("@Codigo", curso.Codigo_curso);
					cmd.Parameters.AddWithValue("@Nombre", curso.Nombre_curso);
					cmd.Parameters.AddWithValue("@Profesor", curso.Profesor_asignado);
					cmd.Parameters.AddWithValue("@Edificio", curso.Edificio_asignado);
					cmd.Parameters.AddWithValue("@Aula", curso.Numero_aula);
					cmd.Parameters.AddWithValue("@Capacidad", curso.Capacidad_maxima);

					cmd.ExecuteNonQuery();
				}

				return RedirectToAction(nameof(Index));
			}

			return View(curso);
		}

		// EDIT GET
		public IActionResult Edit(int id)
		{
			ProgramacionCursos curso = new ProgramacionCursos();

			using (SqlConnection conn = _conexion.GetConnection())
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("SELECT * FROM Programacioncursos WHERE Idprogramacioncursos = @Id", conn);
				cmd.Parameters.AddWithValue("@Id", id);
				SqlDataReader reader = cmd.ExecuteReader();

				if (reader.Read())
				{
					curso.Idprogramacioncursos = Convert.ToInt32(reader["Idprogramacioncursos"]);
					curso.Codigo_curso = reader["Codigo_curso"].ToString();
					curso.Nombre_curso = reader["Nombre_curso"].ToString();
					curso.Profesor_asignado = reader["Profesor_asignado"].ToString();
					curso.Edificio_asignado = reader["Edificio_asignado"].ToString();
					curso.Numero_aula = Convert.ToInt32(reader["Numero_aula"]);
					curso.Capacidad_maxima = Convert.ToInt32(reader["Capacidad_maxima"]);
				}
			}

			return View(curso);
		}

		// EDIT POST
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Edit(ProgramacionCursos curso)
		{
			if (ModelState.IsValid)
			{
				using (SqlConnection conn = _conexion.GetConnection())
				{
					conn.Open();
					SqlCommand cmd = new SqlCommand(@"
                        UPDATE Programacioncursos
                        SET Codigo_curso = @Codigo,
                            Nombre_curso = @Nombre,
                            Profesor_asignado = @Profesor,
                            Edificio_asignado = @Edificio,
                            Numero_aula = @Aula,
                            Capacidad_maxima = @Capacidad
                        WHERE Idprogramacioncursos = @Id", conn);

					cmd.Parameters.AddWithValue("@Codigo", curso.Codigo_curso);
					cmd.Parameters.AddWithValue("@Nombre", curso.Nombre_curso);
					cmd.Parameters.AddWithValue("@Profesor", curso.Profesor_asignado);
					cmd.Parameters.AddWithValue("@Edificio", curso.Edificio_asignado);
					cmd.Parameters.AddWithValue("@Aula", curso.Numero_aula);
					cmd.Parameters.AddWithValue("@Capacidad", curso.Capacidad_maxima);
					cmd.Parameters.AddWithValue("@Id", curso.Idprogramacioncursos);

					cmd.ExecuteNonQuery();
				}

				return RedirectToAction(nameof(Index));
			}

			return View(curso);
		}

		// DELETE GET
		public IActionResult Delete(int id)
		{
			ProgramacionCursos curso = new ProgramacionCursos();

			using (SqlConnection conn = _conexion.GetConnection())
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("SELECT * FROM Programacioncursos WHERE Idprogramacioncursos = @Id", conn);
				cmd.Parameters.AddWithValue("@Id", id);
				SqlDataReader reader = cmd.ExecuteReader();

				if (reader.Read())
				{
					curso.Idprogramacioncursos = Convert.ToInt32(reader["Idprogramacioncursos"]);
					curso.Codigo_curso = reader["Codigo_curso"].ToString();
					curso.Nombre_curso = reader["Nombre_curso"].ToString();
					curso.Profesor_asignado = reader["Profesor_asignado"].ToString();
					curso.Edificio_asignado = reader["Edificio_asignado"].ToString();
					curso.Numero_aula = Convert.ToInt32(reader["Numero_aula"]);
					curso.Capacidad_maxima = Convert.ToInt32(reader["Capacidad_maxima"]);
				}
			}

			return View(curso);
		}

		// DELETE POST
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Delete(ProgramacionCursos curso)
		{
			using (SqlConnection conn = _conexion.GetConnection())
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("DELETE FROM Programacioncursos WHERE Idprogramacioncursos = @Id", conn);
				cmd.Parameters.AddWithValue("@Id", curso.Idprogramacioncursos);
				cmd.ExecuteNonQuery();
			}

			return RedirectToAction(nameof(Index));
		}
	}
}
