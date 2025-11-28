using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;

namespace Hotel.Application.Services;

public class ClientService : IClientService
{
    private readonly IClientRepository _clientRepo;

    public ClientService(IClientRepository clientRepo)
    {
        _clientRepo = clientRepo;
    }

    public async Task<Client> CreateClientAsync(Client client)
    {
        await _clientRepo.AddAsync(client);
        await _clientRepo.SaveChangesAsync();
        return client;
    }

    public async Task<Client?> GetClientAsync(Guid id) => await _clientRepo.GetByIdAsync(id) as Client;

    public async Task<Client?> GetByEmailAsync(string email) => await _clientRepo.GetByEmailAsync(email);
}
