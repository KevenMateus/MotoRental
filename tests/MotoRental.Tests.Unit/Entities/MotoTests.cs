using MotoRental.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace MotoRental.Tests.Unit.Entities;

public class MotoTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateMoto()
    {
        // Arrange
        var identificador = "moto123";
        var ano = 2020;
        var modelo = "Test Model";
        var placa = "ABC-1234";

        // Act
        var moto = new Moto(identificador, ano, modelo, placa);

        // Assert
        moto.Identificador.Should().Be(identificador);
        moto.Ano.Should().Be(ano);
        moto.Modelo.Should().Be(modelo);
        moto.Placa.Should().Be(placa);
        moto.IsActive.Should().BeTrue();
        moto.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void UpdatePlate_WithValidPlate_ShouldUpdatePlate()
    {
        // Arrange
        var moto = new Moto("moto123", 2020, "Test Model", "ABC-1234");
        var newPlate = "XYZ-5678";

        // Act
        moto.UpdatePlate(newPlate);

        // Assert
        moto.Placa.Should().Be(newPlate);
        moto.UpdatedAt.Should().NotBeNull();
        moto.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void UpdatePlate_WithEmptyPlate_ShouldThrowArgumentException()
    {
        // Arrange
        var moto = new Moto("moto123", 2020, "Test Model", "ABC-1234");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => moto.UpdatePlate(""));
        Assert.Throws<ArgumentException>(() => moto.UpdatePlate("   "));
    }

    [Theory]
    [InlineData(2024, true)]
    [InlineData(2020, false)]
    [InlineData(2023, false)]
    public void IsYear2024_WithDifferentYears_ShouldReturnCorrectResult(int ano, bool expected)
    {
        // Arrange
        var moto = new Moto("moto123", ano, "Test Model", "ABC-1234");

        // Act
        var result = moto.IsYear2024();

        // Assert
        result.Should().Be(expected);
    }
}
