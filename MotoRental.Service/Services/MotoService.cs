using AutoMapper;
using MotoRental.Domain.DTOs;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Interfaces.Repositories;
using MotoRental.Domain.Interfaces.Services;

namespace MotoRental.Service.Services;

public class MotoService : IMotoService
{
    private readonly IMotoRepository _motoRepository;
    private readonly IMapper _mapper;
    private readonly IMessageService _messageService;

    public MotoService(IMotoRepository motoRepository, IMapper mapper, IMessageService messageService)
    {
        _motoRepository = motoRepository;
        _mapper = mapper;
        _messageService = messageService;
    }

    public async Task<MotoDto> CreateAsync(CreateMotoDto createMotoDto)
    {
        // Validate plate uniqueness
        if (await _motoRepository.PlateExistsAsync(createMotoDto.Placa))
            throw new InvalidOperationException("Plate already exists");

        var moto = _mapper.Map<Moto>(createMotoDto);
        var createdMoto = await _motoRepository.CreateAsync(moto);

        // Publish message for moto registered
        await _messageService.PublishMotoRegisteredAsync(
            createdMoto.Id, createdMoto.Ano, createdMoto.Modelo, createdMoto.Placa);

        return _mapper.Map<MotoDto>(createdMoto);
    }

    public async Task<IEnumerable<MotoDto>> GetAllAsync(string? plate = null)
    {
        IEnumerable<Moto> motos;

        if (string.IsNullOrEmpty(plate))
            motos = await _motoRepository.GetAllAsync();
        else
            motos = await _motoRepository.GetByPlateFilterAsync(plate);

        return _mapper.Map<IEnumerable<MotoDto>>(motos);
    }

    public async Task<MotoDto?> GetByIdAsync(string id)
    {
        var moto = await _motoRepository.GetByIdAsync(id);
        return moto != null ? _mapper.Map<MotoDto>(moto) : null;
    }

    public async Task<MotoDto> UpdatePlateAsync(string id, UpdateMotoPlateDto updateMotoPlateDto)
    {
        var moto = await _motoRepository.GetByIdAsync(id);
        if (moto == null)
            throw new InvalidOperationException("Moto not found");

        // Validate plate uniqueness
        if (await _motoRepository.PlateExistsAsync(updateMotoPlateDto.Placa))
            throw new InvalidOperationException("Plate already exists");

        moto.UpdatePlate(updateMotoPlateDto.Placa);
        var updatedMoto = await _motoRepository.UpdateAsync(moto);

        return _mapper.Map<MotoDto>(updatedMoto);
    }

    public async Task DeleteAsync(string id)
    {
        var moto = await _motoRepository.GetByIdAsync(id);
        if (moto == null)
            throw new InvalidOperationException("Moto not found");

        // Check if moto has active rentals
        if (await _motoRepository.HasActiveRentalsAsync(id))
            throw new InvalidOperationException("Cannot delete moto with active rentals");

        await _motoRepository.DeleteAsync(id);
    }
}
