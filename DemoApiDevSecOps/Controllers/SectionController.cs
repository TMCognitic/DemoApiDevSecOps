using DemoApiDevSecOps.Dtos;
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
            sqlCommand.CommandText = "SELECT section_id AS Id, section_name AS Name, delegate_id AS DelegateId FROM section;";
            sqlConnection.Open();
            List<Section> sections = new List<Section>();

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            while (reader.Read())
            {
                sections.Add(new Section() { Id = (int)reader["Id"], Name = (string)reader["Name"], DelegateId = (reader["DelegateId"] is DBNull ? null : (int)reader["DelegateId"]) });
            }

            return Ok(sections.Select(s => new SectionDto() { Id = s.Id, Name = s.Name }));            
        }

        //Route : https://localhost:7137/api/section/{id}
        //Verb : Get

        /// <returns cref="HttpStatusCode"></returns>
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            using SqlCommand sqlCommand = sqlConnection.CreateCommand();
            sqlCommand.CommandText = "SELECT section_id AS Id, section_name AS Name, delegate_id AS DelegateId FROM section WHERE section_id = @Id;";
            sqlCommand.Parameters.AddWithValue("Id", id);
            sqlConnection.Open();
            Section? section = null;

            using SqlDataReader reader = sqlCommand.ExecuteReader();

            if (reader.Read())
            {
                section = new Section() { Id = (int)reader["Id"], Name = (string)reader["Name"], DelegateId = (reader["DelegateId"] is DBNull ? null : (int)reader["DelegateId"]) };
            }

            if (section is null)
                return NotFound();

            return Ok(new SectionDto() { Id = section.Id, Name = section.Name });
        }

        [HttpPost]
        public IActionResult Post(CreateSectionDto dto)
        {
            try
            {
                using SqlConnection sqlConnection = new SqlConnection(_connectionString);
                using SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "INSERT INTO section (section_id, section_name) VALUES (@Id, @Name);";
                sqlCommand.Parameters.AddWithValue("Id", dto.Id);
                sqlCommand.Parameters.AddWithValue("Name", dto.Name);
                sqlConnection.Open();

                int rowsCount = sqlCommand.ExecuteNonQuery();
                return Ok(new { RowsCount = rowsCount });
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }

        [HttpPut]
        [HttpPatch]
        public IActionResult Update(ChangeDelageteDto dto)
        {
            try
            {
                using SqlConnection sqlConnection = new SqlConnection(_connectionString);
                using SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "UPDATE section SET delegate_id = @DelegateId WHERE section_id = @Id;";
                sqlCommand.Parameters.AddWithValue("Id", dto.Id);
                sqlCommand.Parameters.AddWithValue("DelegateId", (object?)dto?.DelegateId ?? DBNull.Value);
                sqlConnection.Open();

                int rowsCount = sqlCommand.ExecuteNonQuery();
                return Ok(new { RowsCount = rowsCount });
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                if(id < 1)
                {
                    return BadRequest("Invalid Id");
                }

                using SqlConnection sqlConnection = new SqlConnection(_connectionString);
                using SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "DELETE FROM section WHERE section_id = @Id;";
                sqlCommand.Parameters.AddWithValue("Id", id);
                sqlConnection.Open();

                int rowsCount = sqlCommand.ExecuteNonQuery();
                return Ok(new { RowsCount = rowsCount });
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }
    }
}
