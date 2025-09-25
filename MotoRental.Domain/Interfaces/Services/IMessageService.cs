namespace MotoRental.Domain.Interfaces.Services;

public interface IMessageService
{
    Task PublishMotoRegisteredAsync(string motoId, int ano, string modelo, string placa);
}
