using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using System.Data;
using CodeReviewLab.Models;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;

    public UserController(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString("DefaultConnection") ?? _configuration["ConnectionStrings:DefaultConnection"];
    }

    [HttpGet("/user")]
    public async Task<IActionResult> GetUserProfile([FromQuery] string id)
    {
        if (string.IsNullOrWhiteSpace(id) || !int.TryParse(id, out var parsedId))
        {
            return BadRequest("Invalid or missing id");
        }

        using (var connection = new SqliteConnection(_connectionString))
        {
            await connection.OpenAsync();

            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT * FROM users WHERE user_id = @id";
                var param = command.CreateParameter();
                param.ParameterName = "@id";
                param.Value = parsedId;
                command.Parameters.Add(param);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        var profileDto = MapReaderToDto(reader);
                        return Ok(profileDto);
                    }
                }
            }
        }

        return NotFound();
    }

    private UserProfileDto MapReaderToDto(IDataRecord reader)
    {
        return new UserProfileDto
        {
            UserId = reader["user_id"] != DBNull.Value ? Convert.ToInt32(reader["user_id"]) : 0,
            Username = reader["username"] != DBNull.Value ? Convert.ToString(reader["username"]) : null,
            Email = reader["email"] != DBNull.Value ? Convert.ToString(reader["email"]) : null
        };
    }
}
