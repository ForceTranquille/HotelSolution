using Hotel.Domain.Entities;

namespace Hotel.Application.Interfaces;

public interface IClientService
{
    Task<Client> CreateClientAsync(Client client);
    Task<Client?> GetClientAsync(Guid id);
    Task<Client?> GetByEmailAsync(string email);
}
