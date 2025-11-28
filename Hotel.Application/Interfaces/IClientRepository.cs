using Hotel.Domain.Entities;

namespace Hotel.Application.Interfaces;

public interface IClientRepository : IGenericRepository<Client>
{
    Task<Client?> GetByEmailAsync(string email);
}
