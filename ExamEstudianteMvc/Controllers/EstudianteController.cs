using ExamEstudianteMvc.Data;
using ExamEstudianteMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ExamEstudianteMvc.Controllers
{
	public class EstudianteController : Controller
	{
		private readonly Conexion _conexion;

		public EstudianteController(Conexion conexion)
		{
			_conexion = conexion;
		}

		// INDEX 
		public IActionResult Index(string filtro = "activos")
		{
			List<Estudiante> lista = new List<Estudiante>();

			using (SqlConnection conn = _conexion.GetConnection())
			{
				conn.Open();
				string sql = "SELECT * FROM Estuduiante";

				// Aplicar filtro según la selección
				if (filtro == "activos")
				{
					sql += " WHERE Activo = 1";
				}
				else if (filtro == "inactivos")
				{
					sql += " WHERE Activo = 0";
				}
				// Si filtro = "todos", no se aplica WHERE

				SqlCommand cmd = new SqlCommand(sql, conn);
				SqlDataReader reader = cmd.ExecuteReader();

				while (reader.Read())
				{
					lista.Add(new Estudiante
					{
						Idestudiante = Convert.ToInt32(reader["Idestudiante"]),
						Carnet = reader["Carnet"].ToString(),
						Nombre = reader["Nombre"].ToString(),
						Fecha_nacimiento = Convert.ToDateTime(reader["Fecha_nacimiento"]),
						Activo = Convert.ToBoolean(reader["Activo"])
					});
				}
			}

			ViewBag.FiltroActual = filtro;
			return View(lista);
		}

		// Details 
		// Details - muestra todos los campos
		public IActionResult Details(int id)
		{
			Estudiante estudiante = new Estudiante();

			using (SqlConnection conn = _conexion.GetConnection())
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand(
					"SELECT * FROM Estuduiante WHERE Idestudiante = @Id", conn);

				cmd.Parameters.AddWithValue("@Id", id);
				SqlDataReader reader = cmd.ExecuteReader();

				if (reader.Read())
				{
					estudiante.Idestudiante = Convert.ToInt32(reader["Idestudiante"]);
					estudiante.Carnet = reader["Carnet"].ToString();
					estudiante.Nombre = reader["Nombre"].ToString();
					estudiante.Email = reader["Email"]?.ToString() ?? "No especificado";
					estudiante.Telefono = reader["Telefono"]?.ToString() ?? "No especificado";
					estudiante.Fecha_nacimiento = Convert.ToDateTime(reader["Fecha_nacimiento"]);
					estudiante.Carrera_estudiante = reader["Carrera_estudiante"]?.ToString() ?? "No especificado";
					estudiante.Direccion = reader["Direccion"]?.ToString() ?? "No especificado";
					estudiante.Ciudad = reader["Ciudad"]?.ToString() ?? "No especificado";
					estudiante.Departamento = reader["Departamento"]?.ToString() ?? "No especificado";
					estudiante.Activo = Convert.ToBoolean(reader["Activo"]);
					estudiante.Cuota_asignada = Convert.ToDecimal(reader["Cuota_asignada"]);
					estudiante.Materias_ganadas = Convert.ToInt32(reader["Materias_ganadas"]);
				}
			}

			return View(estudiante);
		}

		// Create Get
		public IActionResult Create() => View();

		// Create Post
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Create(Estudiante estudiante)
		{
			if (ModelState.IsValid)
			{
				using (SqlConnection conn = _conexion.GetConnection())
				{
					conn.Open();
					SqlCommand cmd = new SqlCommand(
						@"INSERT INTO Estuduiante
                        (Carnet, Nombre, Email, Telefono, Fecha_nacimiento,
                         Carrera_estudiante, Direccion, Ciudad, Departamento,
                         Activo, Cuota_asignada, Materias_ganadas)
                         VALUES
                        (@Carnet, @Nombre, @Email, @Telefono, @Fecha,
                         @Carrera, @Direccion, @Ciudad, @Departamento,
                         @Activo, @Cuota, @Materias)", conn);

					cmd.Parameters.AddWithValue("@Carnet", estudiante.Carnet);
					cmd.Parameters.AddWithValue("@Nombre", estudiante.Nombre);
					cmd.Parameters.AddWithValue("@Email", estudiante.Email);
					cmd.Parameters.AddWithValue("@Telefono", estudiante.Telefono);
					cmd.Parameters.AddWithValue("@Fecha", estudiante.Fecha_nacimiento);
					cmd.Parameters.AddWithValue("@Carrera", estudiante.Carrera_estudiante);
					cmd.Parameters.AddWithValue("@Direccion", estudiante.Direccion);
					cmd.Parameters.AddWithValue("@Ciudad", estudiante.Ciudad);
					cmd.Parameters.AddWithValue("@Departamento", estudiante.Departamento);
					cmd.Parameters.AddWithValue("@Activo", 1); // siempre activo
					cmd.Parameters.AddWithValue("@Cuota", estudiante.Cuota_asignada);
					cmd.Parameters.AddWithValue("@Materias", estudiante.Materias_ganadas);

					cmd.ExecuteNonQuery();
				}

				return RedirectToAction(nameof(Index));
			}

			return View(estudiante);
		}

		// Edit Get
		public IActionResult Edit(int id)
		{
			Estudiante estudiante = new Estudiante();

			using (SqlConnection conn = _conexion.GetConnection())
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("SELECT * FROM Estuduiante WHERE Idestudiante = @Id", conn);
				cmd.Parameters.AddWithValue("@Id", id);
				SqlDataReader reader = cmd.ExecuteReader();

				if (reader.Read())
				{
					estudiante.Idestudiante = Convert.ToInt32(reader["Idestudiante"]);
					estudiante.Carnet = reader["Carnet"].ToString();
					estudiante.Nombre = reader["Nombre"].ToString();
					estudiante.Email = reader["Email"]?.ToString() ?? string.Empty;
					estudiante.Telefono = reader["Telefono"]?.ToString() ?? string.Empty;
					estudiante.Fecha_nacimiento = Convert.ToDateTime(reader["Fecha_nacimiento"]);
					estudiante.Carrera_estudiante = reader["Carrera_estudiante"]?.ToString() ?? string.Empty;
					estudiante.Direccion = reader["Direccion"]?.ToString() ?? string.Empty;
					estudiante.Ciudad = reader["Ciudad"]?.ToString() ?? string.Empty;
					estudiante.Departamento = reader["Departamento"]?.ToString() ?? string.Empty;
					estudiante.Activo = Convert.ToBoolean(reader["Activo"]);
					estudiante.Cuota_asignada = Convert.ToDecimal(reader["Cuota_asignada"]);
					estudiante.Materias_ganadas = Convert.ToInt32(reader["Materias_ganadas"]);
				}
			}

			return View(estudiante);
		}

		// Edit Post
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Edit(Estudiante estudiante)
		{
			if (ModelState.IsValid)
			{
				using (SqlConnection conn = _conexion.GetConnection())
				{
					conn.Open();
					SqlCommand cmd = new SqlCommand(
						@"UPDATE Estuduiante
                  SET Carnet = @Carnet,
                      Nombre = @Nombre,
                      Email = @Email,
                      Telefono = @Telefono,
                      Fecha_nacimiento = @Fecha,
                      Carrera_estudiante = @Carrera,
                      Direccion = @Direccion,
                      Ciudad = @Ciudad,
                      Departamento = @Departamento,
                      Activo = @Activo,
                      Cuota_asignada = @Cuota,
                      Materias_ganadas = @Materias
                  WHERE Idestudiante = @Id", conn);

					cmd.Parameters.AddWithValue("@Carnet", estudiante.Carnet);
					cmd.Parameters.AddWithValue("@Nombre", estudiante.Nombre);
					cmd.Parameters.AddWithValue("@Email", estudiante.Email ?? (object)DBNull.Value);
					cmd.Parameters.AddWithValue("@Telefono", estudiante.Telefono ?? (object)DBNull.Value);
					cmd.Parameters.AddWithValue("@Fecha", estudiante.Fecha_nacimiento);
					cmd.Parameters.AddWithValue("@Carrera", estudiante.Carrera_estudiante ?? (object)DBNull.Value);
					cmd.Parameters.AddWithValue("@Direccion", estudiante.Direccion ?? (object)DBNull.Value);
					cmd.Parameters.AddWithValue("@Ciudad", estudiante.Ciudad ?? (object)DBNull.Value);
					cmd.Parameters.AddWithValue("@Departamento", estudiante.Departamento ?? (object)DBNull.Value);
					cmd.Parameters.AddWithValue("@Activo", estudiante.Activo);
					cmd.Parameters.AddWithValue("@Cuota", estudiante.Cuota_asignada);
					cmd.Parameters.AddWithValue("@Materias", estudiante.Materias_ganadas);
					cmd.Parameters.AddWithValue("@Id", estudiante.Idestudiante);

					cmd.ExecuteNonQuery();
				}

				return RedirectToAction(nameof(Index));
			}

			return View(estudiante);
		
		}

		// Delete Get
		public IActionResult Delete(int id)
		{
			Estudiante estudiante = new Estudiante();

			using (SqlConnection conn = _conexion.GetConnection())
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand("SELECT * FROM Estuduiante WHERE Idestudiante = @Id", conn);
				cmd.Parameters.AddWithValue("@Id", id);
				SqlDataReader reader = cmd.ExecuteReader();

				if (reader.Read())
				{
					estudiante.Idestudiante = Convert.ToInt32(reader["Idestudiante"]);
					estudiante.Carnet = reader["Carnet"].ToString();
					estudiante.Nombre = reader["Nombre"].ToString();
					estudiante.Fecha_nacimiento = Convert.ToDateTime(reader["Fecha_nacimiento"]);
					estudiante.Activo = Convert.ToBoolean(reader["Activo"]);
				}
			}

			return View(estudiante);
		}

		// Delete Post (Soft Delete)
		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Delete(Estudiante estudiante)
		{
			using (SqlConnection conn = _conexion.GetConnection())
			{
				conn.Open();
				SqlCommand cmd = new SqlCommand(
					@"UPDATE Estuduiante
                      SET Activo = 0
                      WHERE Idestudiante = @Id", conn);
				cmd.Parameters.AddWithValue("@Id", estudiante.Idestudiante);
				cmd.ExecuteNonQuery();
			}

			return RedirectToAction(nameof(Index));
		}
	}
}