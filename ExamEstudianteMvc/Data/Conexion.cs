using Microsoft.Data.SqlClient;
namespace ExamEstudianteMvc.Data

{
	public class Conexion
	{
		private readonly IConfiguration _configuration;

		public Conexion(IConfiguration configuration)
		{
			_configuration = configuration;
		}

		public SqlConnection GetConnection()
		{
			return new SqlConnection(_configuration.GetConnectionString("ConexionDB"));
		}
	}
}

