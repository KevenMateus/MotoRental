using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MotoRental.Domain.DTOs;
using MotoRental.Domain.Interfaces.Services;
using Swashbuckle.AspNetCore.Annotations;

namespace MotoRental.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EntregadoresController : ControllerBase
{
    private readonly IEntregadorService _entregadorService;
    private readonly ILogger<EntregadoresController> _logger;

    public EntregadoresController(IEntregadorService entregadorService, ILogger<EntregadoresController> logger)
    {
        _entregadorService = entregadorService;
        _logger = logger;
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Cadastrar entregador", Description = "Cria um novo entregador na plataforma")]
    [SwaggerResponse(201, "Entregador cadastrado com sucesso", typeof(EntregadorDto))]
    [SwaggerResponse(400, "Dados inválidos", typeof(ErrorResponseDto))]
    [SwaggerResponse(401, "Não autorizado", typeof(ErrorResponseDto))]
    [SwaggerResponse(409, "CNPJ ou CNH já existem", typeof(ErrorResponseDto))]
    public async Task<IActionResult> CreateEntregador([FromBody] CreateEntregadorDto createEntregadorDto)
    {
        try
        {
            var entregador = await _entregadorService.CreateAsync(createEntregadorDto);
            return CreatedAtAction(nameof(GetEntregador), new { id = entregador.Identificador }, entregador);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Invalid operation: {Message}", ex.Message);
            return BadRequest(new ErrorResponseDto
            {
                Message = ex.Message,
                Details = "Verifique se o CNPJ e número da CNH são únicos"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating entregador");
            return BadRequest(new ErrorResponseDto
            {
                Message = "Erro ao cadastrar entregador",
                Details = ex.Message
            });
        }
    }

    [HttpPost("{id}/cnh")]
    [SwaggerOperation(Summary = "Enviar foto da CNH", Description = "Atualiza a imagem da CNH do entregador")]
    [SwaggerResponse(201, "Foto da CNH atualizada com sucesso", typeof(EntregadorDto))]
    [SwaggerResponse(400, "Dados inválidos", typeof(ErrorResponseDto))]
    [SwaggerResponse(401, "Não autorizado", typeof(ErrorResponseDto))]
    [SwaggerResponse(404, "Entregador não encontrado", typeof(ErrorResponseDto))]
    public async Task<IActionResult> UpdateCnhImage(string id, [FromBody] UpdateEntregadorCnhDto updateEntregadorCnhDto)
    {
        try
        {
            var entregador = await _entregadorService.UpdateCnhImageAsync(id, updateEntregadorCnhDto);
            return CreatedAtAction(nameof(GetEntregador), new { id = entregador.Identificador }, entregador);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Invalid operation: {Message}", ex.Message);
            return BadRequest(new ErrorResponseDto
            {
                Message = ex.Message,
                Details = "Formato de imagem deve ser PNG ou BMP"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating entregador CNH image");
            return BadRequest(new ErrorResponseDto
            {
                Message = "Erro ao atualizar foto da CNH",
                Details = ex.Message
            });
        }
    }

    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Consultar entregador por ID", Description = "Busca um entregador específico pelo identificador")]
    [SwaggerResponse(200, "Entregador encontrado", typeof(EntregadorDto))]
    [SwaggerResponse(401, "Não autorizado", typeof(ErrorResponseDto))]
    [SwaggerResponse(404, "Entregador não encontrado", typeof(ErrorResponseDto))]
    [SwaggerResponse(500, "Erro interno do servidor", typeof(ErrorResponseDto))]
    public async Task<IActionResult> GetEntregador(string id)
    {
        try
        {
            var entregador = await _entregadorService.GetByIdAsync(id);
            if (entregador == null)
                return NotFound(new ErrorResponseDto
                {
                    Message = "Entregador não encontrado",
                    Details = $"Nenhum entregador encontrado com o ID: {id}"
                });

            return Ok(entregador);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting entregador by id");
            return StatusCode(500, new ErrorResponseDto
            {
                Message = "Erro interno do servidor",
                Details = ex.Message
            });
        }
    }
}
