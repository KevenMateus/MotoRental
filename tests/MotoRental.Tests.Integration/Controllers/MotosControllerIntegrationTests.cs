using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MotoRental.Data.Context;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Xunit;
using FluentAssertions;

namespace MotoRental.Tests.Integration.Controllers;

public class MotosControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public MotosControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove the real database
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<MotoRentalContext>));
                if (descriptor != null)
                    services.Remove(descriptor);

                // Add in-memory database
                services.AddDbContext<MotoRentalContext>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryDbForTesting");
                });

                // Build the service provider
                var sp = services.BuildServiceProvider();
                
                // Create a scope to obtain a reference to the database context
                using (var scope = sp.CreateScope())
                {
                    var scopedServices = scope.ServiceProvider;
                    var db = scopedServices.GetRequiredService<MotoRentalContext>();
                    
                    // Ensure the database is created
                    db.Database.EnsureCreated();
                }
            });
        });
        
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task CreateMoto_WithValidData_ShouldReturnCreated()
    {
        // Arrange
        var motoDto = new
        {
            identificador = "moto123",
            ano = 2024,
            modelo = "Honda CB 600F",
            placa = "ABC-1234"
        };

        var json = JsonSerializer.Serialize(motoDto);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/motos", content);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var createdMoto = JsonSerializer.Deserialize<JsonElement>(responseContent);
        
        createdMoto.GetProperty("identificador").GetString().Should().Be(motoDto.identificador);
        createdMoto.GetProperty("ano").GetInt32().Should().Be(motoDto.ano);
        createdMoto.GetProperty("modelo").GetString().Should().Be(motoDto.modelo);
        createdMoto.GetProperty("placa").GetString().Should().Be(motoDto.placa);
    }

    [Fact]
    public async Task CreateMoto_WithDuplicatePlate_ShouldReturnBadRequest()
    {
        // Arrange
        var motoDto1 = new
        {
            identificador = "moto123",
            ano = 2024,
            modelo = "Honda CB 600F",
            placa = "ABC-1234"
        };

        var motoDto2 = new
        {
            identificador = "moto456",
            ano = 2023,
            modelo = "Yamaha MT-09",
            placa = "ABC-1234" // Same plate
        };

        var json1 = JsonSerializer.Serialize(motoDto1);
        var content1 = new StringContent(json1, Encoding.UTF8, "application/json");
        
        var json2 = JsonSerializer.Serialize(motoDto2);
        var content2 = new StringContent(json2, Encoding.UTF8, "application/json");

        // Act
        await _client.PostAsync("/api/motos", content1); // First moto
        var response = await _client.PostAsync("/api/motos", content2); // Second moto with same plate

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetMotos_ShouldReturnOkWithEmptyList()
    {
        // Act
        var response = await _client.GetAsync("/api/motos");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var motos = JsonSerializer.Deserialize<JsonElement[]>(responseContent);
        
        motos.Should().NotBeNull();
        motos.Should().BeEmpty();
    }

    [Fact]
    public async Task GetMoto_WithNonExistentId_ShouldReturnNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/motos/nonexistent");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
    }
}
