using AutoMapper;
using MotoRental.Domain.DTOs;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Enums;
using MotoRental.Domain.Interfaces.Repositories;
using MotoRental.Domain.Interfaces.Services;

namespace MotoRental.Service.Services;

public class LocacaoService : ILocacaoService
{
    private readonly ILocacaoRepository _locacaoRepository;
    private readonly IMotoRepository _motoRepository;
    private readonly IEntregadorRepository _entregadorRepository;
    private readonly IMapper _mapper;

    public LocacaoService(ILocacaoRepository locacaoRepository,
                         IMotoRepository motoRepository,
                         IEntregadorRepository entregadorRepository,
                         IMapper mapper)
    {
        _locacaoRepository = locacaoRepository;
        _motoRepository = motoRepository;
        _entregadorRepository = entregadorRepository;
        _mapper = mapper;
    }

    public async Task<LocacaoDto> CreateAsync(CreateLocacaoDto createLocacaoDto)
    {
        // Validate entregador exists and can rent moto
        var entregador = await _entregadorRepository.GetByIdAsync(createLocacaoDto.EntregadorId);
        if (entregador == null)
            throw new InvalidOperationException("Entregador not found");

        if (!entregador.CanRentMoto())
            throw new InvalidOperationException("Entregador is not eligible to rent motos (CNH type A or AB required)");

        // Check if entregador already has active rental
        if (await _locacaoRepository.HasActiveRentalAsync(createLocacaoDto.EntregadorId))
            throw new InvalidOperationException("Entregador already has an active rental");

        // Validate moto exists and is available
        var moto = await _motoRepository.GetByIdAsync(createLocacaoDto.MotoId);
        if (moto == null)
            throw new InvalidOperationException("Moto not found");

        if (await _locacaoRepository.IsMotoRentedAsync(createLocacaoDto.MotoId))
            throw new InvalidOperationException("Moto is already rented");

        // Validate dates
        if (createLocacaoDto.DataInicio <= DateTime.UtcNow.Date)
            throw new InvalidOperationException("Start date must be after today");

        if (createLocacaoDto.DataTermino <= createLocacaoDto.DataInicio)
            throw new InvalidOperationException("End date must be after start date");

        if (createLocacaoDto.DataPrevisaoTermino != createLocacaoDto.DataTermino)
            throw new InvalidOperationException("Expected end date must match end date");

        // Validate plan
        if (!Enum.IsDefined(typeof(PlanoLocacao), createLocacaoDto.Plano))
            throw new InvalidOperationException("Invalid rental plan");

        var locacao = _mapper.Map<Locacao>(createLocacaoDto);
        var createdLocacao = await _locacaoRepository.CreateAsync(locacao);

        return _mapper.Map<LocacaoDto>(createdLocacao);
    }

    public async Task<LocacaoResponseDto?> GetByIdAsync(string id)
    {
        var locacao = await _locacaoRepository.GetByIdAsync(id);
        return locacao != null ? _mapper.Map<LocacaoResponseDto>(locacao) : null;
    }

    public async Task<LocacaoResponseDto> UpdateReturnDateAsync(string id, UpdateLocacaoDevolucaoDto updateLocacaoDevolucaoDto)
    {
        var locacao = await _locacaoRepository.GetByIdAsync(id);
        if (locacao == null)
            throw new InvalidOperationException("Locacao not found");

        if (locacao.DataDevolucao.HasValue)
            throw new InvalidOperationException("Return date already set");

        if (updateLocacaoDevolucaoDto.DataDevolucao < locacao.DataInicio)
            throw new InvalidOperationException("Return date cannot be before start date");

        locacao.SetReturnDate(updateLocacaoDevolucaoDto.DataDevolucao);
        var updatedLocacao = await _locacaoRepository.UpdateAsync(locacao);

        return _mapper.Map<LocacaoResponseDto>(updatedLocacao);
    }
}
