using Microsoft.AspNetCore.Mvc;
using MotoRental.Domain.DTOs;
using MotoRental.Domain.Interfaces.Services;
using Swashbuckle.AspNetCore.Annotations;

namespace MotoRental.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("login")]
    [SwaggerOperation(Summary = "Autenticar usuário", Description = "Realiza login e retorna token JWT")]
    [SwaggerResponse(200, "Login realizado com sucesso", typeof(LoginResponseDto))]
    [SwaggerResponse(400, "Dados inválidos", typeof(ErrorResponseDto))]
    [SwaggerResponse(401, "Credenciais inválidas", typeof(ErrorResponseDto))]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            var result = await _authService.AuthenticateAsync(loginDto);
            
            if (result == null)
            {
                return Unauthorized(new ErrorResponseDto
                {
                    Message = "Credenciais inválidas",
                    Details = "Usuário ou senha incorretos"
                });
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during authentication");
            return BadRequest(new ErrorResponseDto
            {
                Message = "Erro interno do servidor",
                Details = ex.Message
            });
        }
    }
}
