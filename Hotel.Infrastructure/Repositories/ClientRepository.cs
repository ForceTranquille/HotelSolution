using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Repositories;

public class ClientRepository : GenericRepository<Client>, IClientRepository
{
    public ClientRepository(HotelDbContext ctx) : base(ctx)
    {
    }

    public async Task<Client?> GetByEmailAsync(string email)
    {
        return await _ctx.Clients.FirstOrDefaultAsync(c => c.Email == email);
    }
}
