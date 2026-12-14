using DemoApiDevSecOps.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Net;

namespace DemoApiDevSecOps.Controllers
{
    [ApiController]
    [Route("api/section")]
    public class SectionController : ControllerBase
    {
        private const string _connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DbDSlide;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        //Route : https://localhost:7137/api/section
        //Verb : Get
        [HttpGet]
        public IActionResult Get()
        {
            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            using SqlCommand sqlCommand = sqlConnection.CreateCommand();
            sqlCommand.CommandText = "SELECT section_id AS Id, section_name AS Name FROM section;";
            sqlConnection.Open();
            List<Section> sections = new List<Section>();

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            while (reader.Read())
            {
                sections.Add(new Section() { Id = (int)reader["Id"], Name = (string)reader["Name"] });
            }

            return Ok(sections);            
        }

        //Route : https://localhost:7137/api/section/{id}
        //Verb : Get

        /// <returns cref="HttpStatusCode"></returns>
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            using SqlCommand sqlCommand = sqlConnection.CreateCommand();
            sqlCommand.CommandText = "SELECT section_id AS Id, section_name AS Name FROM section WHERE section_id = @Id;";
            sqlCommand.Parameters.AddWithValue("Id", id);
            sqlConnection.Open();
            Section? section = null;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (reader.Read())
            {
                section = new Section() { Id = (int)reader["Id"], Name = (string)reader["Name"] };
            }

            if (section is null)
                return NotFound();

            return Ok(section);
        }
    }
}
