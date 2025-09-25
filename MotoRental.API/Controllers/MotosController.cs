using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MotoRental.Domain.DTOs;
using MotoRental.Domain.Interfaces.Services;
using Swashbuckle.AspNetCore.Annotations;

namespace MotoRental.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MotosController : ControllerBase
{
    private readonly IMotoService _motoService;
    private readonly ILogger<MotosController> _logger;

    public MotosController(IMotoService motoService, ILogger<MotosController> logger)
    {
        _motoService = motoService;
        _logger = logger;
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Cadastrar uma nova moto", Description = "Cria uma nova moto na plataforma")]
    [SwaggerResponse(201, "Moto cadastrada com sucesso", typeof(MotoDto))]
    [SwaggerResponse(400, "Dados inválidos", typeof(ErrorResponseDto))]
    [SwaggerResponse(401, "Não autorizado", typeof(ErrorResponseDto))]
    [SwaggerResponse(409, "Placa já existe", typeof(ErrorResponseDto))]
    public async Task<IActionResult> CreateMoto([FromBody] CreateMotoDto createMotoDto)
    {
        try
        {
            var moto = await _motoService.CreateAsync(createMotoDto);
            return CreatedAtAction(nameof(GetMoto), new { id = moto.Identificador }, moto);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Invalid operation: {Message}", ex.Message);
            return BadRequest(new ErrorResponseDto
            {
                Message = ex.Message,
                Details = "Verifique os dados enviados e tente novamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating moto");
            return BadRequest(new ErrorResponseDto
            {
                Message = "Erro ao cadastrar moto",
                Details = ex.Message
            });
        }
    }

    [HttpGet]
    [SwaggerOperation(Summary = "Consultar motos existentes", Description = "Lista todas as motos ou filtra por placa")]
    [SwaggerResponse(200, "Lista de motos retornada com sucesso", typeof(IEnumerable<MotoDto>))]
    [SwaggerResponse(401, "Não autorizado", typeof(ErrorResponseDto))]
    [SwaggerResponse(500, "Erro interno do servidor", typeof(ErrorResponseDto))]
    public async Task<IActionResult> GetMotos([FromQuery] string? placa = null)
    {
        try
        {
            var motos = await _motoService.GetAllAsync(placa);
            return Ok(motos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting motos");
            return StatusCode(500, new ErrorResponseDto
            {
                Message = "Erro interno do servidor",
                Details = ex.Message
            });
        }
    }

    [HttpPut("{id}/placa")]
    [SwaggerOperation(Summary = "Modificar a placa de uma moto", Description = "Atualiza a placa de uma moto existente")]
    [SwaggerResponse(200, "Placa modificada com sucesso", typeof(object))]
    [SwaggerResponse(400, "Dados inválidos", typeof(ErrorResponseDto))]
    [SwaggerResponse(401, "Não autorizado", typeof(ErrorResponseDto))]
    [SwaggerResponse(404, "Moto não encontrada", typeof(ErrorResponseDto))]
    [SwaggerResponse(409, "Placa já existe", typeof(ErrorResponseDto))]
    public async Task<IActionResult> UpdateMotoPlate(string id, [FromBody] UpdateMotoPlateDto updateMotoPlateDto)
    {
        try
        {
            var moto = await _motoService.UpdatePlateAsync(id, updateMotoPlateDto);
            return Ok(new { mensagem = "Placa modificada com sucesso" });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Invalid operation: {Message}", ex.Message);
            return BadRequest(new ErrorResponseDto
            {
                Message = ex.Message,
                Details = "Verifique os dados enviados e tente novamente"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating moto plate");
            return BadRequest(new ErrorResponseDto
            {
                Message = "Erro ao atualizar placa",
                Details = ex.Message
            });
        }
    }

    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Consultar moto por ID", Description = "Busca uma moto específica pelo identificador")]
    [SwaggerResponse(200, "Moto encontrada", typeof(MotoDto))]
    [SwaggerResponse(400, "Request mal formada", typeof(ErrorResponseDto))]
    [SwaggerResponse(401, "Não autorizado", typeof(ErrorResponseDto))]
    [SwaggerResponse(404, "Moto não encontrada", typeof(ErrorResponseDto))]
    public async Task<IActionResult> GetMoto(string id)
    {
        try
        {
            var moto = await _motoService.GetByIdAsync(id);
            if (moto == null)
                return NotFound(new ErrorResponseDto
                {
                    Message = "Moto não encontrada",
                    Details = $"Nenhuma moto encontrada com o ID: {id}"
                });

            return Ok(moto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting moto by id");
            return BadRequest(new ErrorResponseDto
            {
                Message = "Request mal formada",
                Details = ex.Message
            });
        }
    }

    [HttpDelete("{id}")]
    [SwaggerOperation(Summary = "Remover uma moto", Description = "Remove uma moto da plataforma (apenas se não tiver locações ativas)")]
    [SwaggerResponse(200, "Moto removida com sucesso", typeof(object))]
    [SwaggerResponse(400, "Dados inválidos", typeof(ErrorResponseDto))]
    [SwaggerResponse(401, "Não autorizado", typeof(ErrorResponseDto))]
    [SwaggerResponse(404, "Moto não encontrada", typeof(ErrorResponseDto))]
    [SwaggerResponse(409, "Moto possui locações ativas", typeof(ErrorResponseDto))]
    public async Task<IActionResult> DeleteMoto(string id)
    {
        try
        {
            await _motoService.DeleteAsync(id);
            return Ok(new { mensagem = "Moto removida com sucesso" });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Invalid operation: {Message}", ex.Message);
            return BadRequest(new ErrorResponseDto
            {
                Message = ex.Message,
                Details = "Não é possível remover motos com locações ativas"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting moto");
            return BadRequest(new ErrorResponseDto
            {
                Message = "Erro ao remover moto",
                Details = ex.Message
            });
        }
    }
}
