using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using StarlingHome.Api.Dtos;
namespace StarlingHome.Api.Controllers;
[ApiController,Route("api/admin/auth")]
public class AuthController(IConfiguration config):ControllerBase {
    [HttpPost("login")] public IActionResult Login(AdminLoginRequest request) {
        var user=config["Admin:Username"]; var pass=config["Admin:Password"]; var key=config["Jwt:Key"];
        if(string.IsNullOrWhiteSpace(user)||string.IsNullOrWhiteSpace(pass)) return StatusCode(503,new {message="Admin credentials not configured."});
        if(request.Username!=user || request.Password!=pass) return Unauthorized(new {message="Invalid credentials."});
        if(string.IsNullOrWhiteSpace(key)||key.Length<32) return StatusCode(503,new {message="JWT key must contain at least 32 characters."});
        var expires=DateTimeOffset.UtcNow.AddHours(4);
        var claims=new[]{new Claim(ClaimTypes.Name,user),new Claim(ClaimTypes.Role,"Admin")};
        var creds=new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),SecurityAlgorithms.HmacSha256);
        var token=new JwtSecurityToken(config["Jwt:Issuer"]??"StarlingHome",config["Jwt:Audience"]??"StarlingHomeWeb",
            claims,expires:expires.UtcDateTime,signingCredentials:creds);
        return Ok(new AdminLoginResponse(new JwtSecurityTokenHandler().WriteToken(token),expires));
    }
}
