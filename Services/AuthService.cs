using Dapper;
using System.Threading.Tasks;
using System.Data;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using BCrypt.Net;
using SchoolApp.API.Data;
using SchoolApp.API.Models;
namespace SchoolApp.API.Services{
public class AuthService
{
    private readonly DapperContext _context;
    private readonly IConfiguration _config;

    public AuthService(DapperContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

   public async Task<string> Register(RegisterDto dto)
{
    using var connection = _context.CreateConnection();

    var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

    var query = @"INSERT INTO Users (Name, Email, PasswordHash)
                  VALUES (@Name, @Email, @PasswordHash)";

    await connection.ExecuteAsync(query, new
    {
        dto.Name,
        dto.Email,
        PasswordHash = hashedPassword
    });

    return "User Registered";
}
    public async Task<string> Login(string email, string password)
    {
        using var connection = _context.CreateConnection();

        var user = await connection.QueryFirstOrDefaultAsync<User>(
            "SELECT * FROM Users WHERE Email = @Email",
            new { Email = email });

        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            return null;

        return GenerateJwtToken(user);
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            claims: claims,
            expires: DateTime.Now.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
}