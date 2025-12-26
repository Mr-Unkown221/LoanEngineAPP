using LoanEngine_DAL;
using LoanEngine_DAL.DTOs;
using LoanEngine_DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LoanEngine_WebServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly Repository _repo;
        private readonly IConfiguration _config;

        public AuthController(Repository repo, IConfiguration config)
        {
            _repo = repo;
            _config = config;
        }

        [HttpPost]
        [Route("Login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            try
            {
                if (dto == null)
                    return BadRequest("Login data is missing");

                var user = _repo.ValidateUser(dto);

                if (user == null)
                    return Unauthorized("Invalid username or password");

                // 🔐 JWT config
                var jwtKey = _config["Jwt:Key"];
                var jwtIssuer = _config["Jwt:Issuer"];
                var jwtAudience = _config["Jwt:Audience"];
                var jwtExpiry = _config["Jwt:ExpiryMinutes"];

                if (string.IsNullOrEmpty(jwtKey) ||
                    string.IsNullOrEmpty(jwtIssuer) ||
                    string.IsNullOrEmpty(jwtAudience) ||
                    string.IsNullOrEmpty(jwtExpiry))
                {
                    return StatusCode(500, "JWT configuration missing");
                }

                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role)
                };

                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)
                );

                var token = new JwtSecurityToken(
                    issuer: jwtIssuer,
                    audience: jwtAudience,
                    claims: claims,
                    expires: DateTime.Now.AddMinutes(Convert.ToInt32(jwtExpiry)),
                    signingCredentials: new SigningCredentials(
                        key, SecurityAlgorithms.HmacSha256)
                );

                return Ok(new AuthResponseDto
                {
                    Token = new JwtSecurityTokenHandler().WriteToken(token),
                    Role = user.Role
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
