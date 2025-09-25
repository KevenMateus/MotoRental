using AutoMapper;
using Moq;
using MotoRental.Domain.DTOs;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Enums;
using MotoRental.Domain.Interfaces.Repositories;
using MotoRental.Domain.Interfaces.Services;
using MotoRental.Service.AutoMapper;
using MotoRental.Service.Services;
using FluentAssertions;
using Xunit;

namespace MotoRental.Tests.Unit.Services;

public class MotoServiceTests
{
    private readonly Mock<IMotoRepository> _motoRepositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<IMessageService> _messageServiceMock;
    private readonly MotoService _motoService;

    public MotoServiceTests()
    {
        _motoRepositoryMock = new Mock<IMotoRepository>();
        _mapperMock = new Mock<IMapper>();
        _messageServiceMock = new Mock<IMessageService>();
        _motoService = new MotoService(_motoRepositoryMock.Object, _mapperMock.Object, _messageServiceMock.Object);
    }

    [Fact]
    public async Task CreateAsync_WhenPlateExists_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var createMotoDto = new CreateMotoDto
        {
            Identificador = "moto123",
            Ano = 2020,
            Modelo = "Test Model",
            Placa = "ABC-1234"
        };

        _motoRepositoryMock.Setup(x => x.PlateExistsAsync(createMotoDto.Placa))
            .ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _motoService.CreateAsync(createMotoDto));
    }

    [Fact]
    public async Task CreateAsync_WhenValidData_ShouldCreateMotoAndPublishMessage()
    {
        // Arrange
        var createMotoDto = new CreateMotoDto
        {
            Identificador = "moto123",
            Ano = 2020,
            Modelo = "Test Model",
            Placa = "ABC-1234"
        };

        var moto = new Moto(createMotoDto.Identificador, createMotoDto.Ano, 
                           createMotoDto.Modelo, createMotoDto.Placa);
        var motoDto = new MotoDto
        {
            Identificador = createMotoDto.Identificador,
            Ano = createMotoDto.Ano,
            Modelo = createMotoDto.Modelo,
            Placa = createMotoDto.Placa
        };

        _motoRepositoryMock.Setup(x => x.PlateExistsAsync(createMotoDto.Placa))
            .ReturnsAsync(false);
        _motoRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<Moto>()))
            .ReturnsAsync(moto);
        _mapperMock.Setup(x => x.Map<Moto>(createMotoDto))
            .Returns(moto);
        _mapperMock.Setup(x => x.Map<MotoDto>(moto))
            .Returns(motoDto);

        // Act
        var result = await _motoService.CreateAsync(createMotoDto);

        // Assert
        result.Should().NotBeNull();
        result.Identificador.Should().Be(createMotoDto.Identificador);
        result.Ano.Should().Be(createMotoDto.Ano);
        result.Modelo.Should().Be(createMotoDto.Modelo);
        result.Placa.Should().Be(createMotoDto.Placa);

        _motoRepositoryMock.Verify(x => x.CreateAsync(It.IsAny<Moto>()), Times.Once);
        _messageServiceMock.Verify(x => x.PublishMotoRegisteredAsync(
            moto.Id, moto.Ano, moto.Modelo, moto.Placa), Times.Once);
    }

    [Fact]
    public async Task UpdatePlateAsync_WhenMotoNotFound_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var id = "moto123";
        var updatePlateDto = new UpdateMotoPlateDto { Placa = "XYZ-5678" };

        _motoRepositoryMock.Setup(x => x.GetByIdAsync(id))
            .ReturnsAsync((Moto?)null);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _motoService.UpdatePlateAsync(id, updatePlateDto));
    }

    [Fact]
    public async Task DeleteAsync_WhenMotoHasActiveRentals_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var id = "moto123";
        var moto = new Moto("moto123", 2020, "Test Model", "ABC-1234");

        _motoRepositoryMock.Setup(x => x.GetByIdAsync(id))
            .ReturnsAsync(moto);
        _motoRepositoryMock.Setup(x => x.HasActiveRentalsAsync(id))
            .ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _motoService.DeleteAsync(id));
    }
}
