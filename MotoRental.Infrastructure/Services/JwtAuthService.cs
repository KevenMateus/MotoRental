using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MotoRental.Domain.DTOs;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Enums;
using MotoRental.Domain.Interfaces.Repositories;
using MotoRental.Domain.Interfaces.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MotoRental.Infrastructure.Services;

public class JwtAuthService : IAuthService
{
    private readonly IConfiguration _configuration;
    private readonly IUsuarioRepository _usuarioRepository;

    public JwtAuthService(IConfiguration configuration, IUsuarioRepository usuarioRepository)
    {
        _configuration = configuration;
        _usuarioRepository = usuarioRepository;
    }

    public async Task<LoginResponseDto?> AuthenticateAsync(LoginDto loginDto)
    {
        var usuario = await _usuarioRepository.GetByUsernameAsync(loginDto.Username);
        
        if (usuario == null || !usuario.Ativo)
            return null;

        using (var sha256 = System.Security.Cryptography.SHA256.Create())
        {
            var passwordBytes = System.Text.Encoding.UTF8.GetBytes(loginDto.Password);
            var hashBytes = sha256.ComputeHash(passwordBytes);
            var passwordHash = Convert.ToHexString(hashBytes);
            
            if (usuario.PasswordHash != passwordHash)
                return null;
        }

        await _usuarioRepository.UpdateLastLoginAsync(usuario.Id);

        var token = GenerateJwtToken(usuario.Username, usuario.Tipo);
        var expiresAt = DateTime.UtcNow.AddHours(8);

        return new LoginResponseDto
        {
            Token = token,
            ExpiresAt = expiresAt,
            TokenType = "Bearer"
        };
    }

    public async Task<bool> ValidateTokenAsync(string token)
    {
        try
        {
            await Task.Delay(1);
            
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Secret"]!);
            
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = _configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = _configuration["Jwt:Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            return true;
        }
        catch
        {
            return false;
        }
    }

    private string GenerateJwtToken(string username, TipoUsuario tipoUsuario)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Secret"]!);
        
        var role = tipoUsuario switch
        {
            TipoUsuario.Admin => "Admin",
            TipoUsuario.Entregador => "Entregador",
            TipoUsuario.Operador => "Operador",
            _ => "User"
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role),
                new Claim("TipoUsuario", ((int)tipoUsuario).ToString())
            }),
            Expires = DateTime.UtcNow.AddHours(8),
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

}
