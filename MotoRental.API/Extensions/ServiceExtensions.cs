using Microsoft.EntityFrameworkCore;
using MotoRental.Data.Context;
using MotoRental.Data.Repositories;
using MotoRental.Domain.Interfaces.Repositories;
using MotoRental.Domain.Interfaces.Services;
using MotoRental.Infrastructure.Services;
using MotoRental.Service.AutoMapper;
using MotoRental.Service.Services;

namespace MotoRental.API.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<MotoRentalContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IMotoRepository, MotoRepository>();
        services.AddScoped<IEntregadorRepository, EntregadorRepository>();
        services.AddScoped<ILocacaoRepository, LocacaoRepository>();
        services.AddScoped<IMotoNotificationRepository, MotoNotificationRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();

        services.AddScoped<IAuthService, JwtAuthService>();
        services.AddScoped<IMotoService, MotoService>();
        services.AddScoped<IEntregadorService, EntregadorService>();
        services.AddScoped<ILocacaoService, LocacaoService>();
        services.AddScoped<IMessageService, RabbitMQMessageService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();

        services.AddAutoMapper(typeof(AutoMapping));
        services.AddHostedService<MotoNotificationConsumer>();

        return services;
    }
}
