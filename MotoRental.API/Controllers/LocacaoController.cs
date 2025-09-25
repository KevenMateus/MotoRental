using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MotoRental.Domain.DTOs;
using MotoRental.Domain.Interfaces.Services;
using Swashbuckle.AspNetCore.Annotations;

namespace MotoRental.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LocacaoController : ControllerBase
{
    private readonly ILocacaoService _locacaoService;
    private readonly ILogger<LocacaoController> _logger;

    public LocacaoController(ILocacaoService locacaoService, ILogger<LocacaoController> logger)
    {
        _locacaoService = locacaoService;
        _logger = logger;
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Alugar uma moto", Description = "Cria uma nova locação de moto")]
    [SwaggerResponse(201, "Locação criada com sucesso", typeof(LocacaoDto))]
    [SwaggerResponse(400, "Dados inválidos", typeof(ErrorResponseDto))]
    [SwaggerResponse(401, "Não autorizado", typeof(ErrorResponseDto))]
    [SwaggerResponse(404, "Entregador ou moto não encontrados", typeof(ErrorResponseDto))]
    [SwaggerResponse(409, "Entregador já possui locação ativa ou moto já está alugada", typeof(ErrorResponseDto))]
    public async Task<IActionResult> CreateLocacao([FromBody] CreateLocacaoDto createLocacaoDto)
    {
        try
        {
            var locacao = await _locacaoService.CreateAsync(createLocacaoDto);
            return CreatedAtAction(nameof(GetLocacao), new { id = locacao.Identificador }, locacao);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Invalid operation: {Message}", ex.Message);
            return BadRequest(new ErrorResponseDto
            {
                Message = ex.Message,
                Details = "Verifique se o entregador pode alugar e se a moto está disponível"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating locacao");
            return BadRequest(new ErrorResponseDto
            {
                Message = "Erro ao criar locação",
                Details = ex.Message
            });
        }
    }

    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Consultar locação por ID", Description = "Busca uma locação específica pelo identificador")]
    [SwaggerResponse(200, "Locação encontrada", typeof(LocacaoResponseDto))]
    [SwaggerResponse(400, "Dados inválidos", typeof(ErrorResponseDto))]
    [SwaggerResponse(401, "Não autorizado", typeof(ErrorResponseDto))]
    [SwaggerResponse(404, "Locação não encontrada", typeof(ErrorResponseDto))]
    public async Task<IActionResult> GetLocacao(string id)
    {
        try
        {
            var locacao = await _locacaoService.GetByIdAsync(id);
            if (locacao == null)
                return NotFound(new ErrorResponseDto
                {
                    Message = "Locação não encontrada",
                    Details = $"Nenhuma locação encontrada com o ID: {id}"
                });

            return Ok(locacao);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting locacao by id");
            return BadRequest(new ErrorResponseDto
            {
                Message = "Erro ao buscar locação",
                Details = ex.Message
            });
        }
    }

    [HttpPut("{id}/devolucao")]
    [SwaggerOperation(Summary = "Informar data de devolução", Description = "Informa a data de devolução e calcula o valor total da locação")]
    [SwaggerResponse(200, "Data de devolução informada com sucesso", typeof(object))]
    [SwaggerResponse(400, "Dados inválidos", typeof(ErrorResponseDto))]
    [SwaggerResponse(401, "Não autorizado", typeof(ErrorResponseDto))]
    [SwaggerResponse(404, "Locação não encontrada", typeof(ErrorResponseDto))]
    [SwaggerResponse(409, "Data de devolução já foi informada", typeof(ErrorResponseDto))]
    public async Task<IActionResult> UpdateReturnDate(string id, [FromBody] UpdateLocacaoDevolucaoDto updateLocacaoDevolucaoDto)
    {
        try
        {
            var locacao = await _locacaoService.UpdateReturnDateAsync(id, updateLocacaoDevolucaoDto);
            return Ok(new { mensagem = "Data de devolução informada com sucesso" });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Invalid operation: {Message}", ex.Message);
            return BadRequest(new ErrorResponseDto
            {
                Message = ex.Message,
                Details = "Verifique se a data de devolução é válida"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating locacao return date");
            return BadRequest(new ErrorResponseDto
            {
                Message = "Erro ao informar data de devolução",
                Details = ex.Message
            });
        }
    }
}
