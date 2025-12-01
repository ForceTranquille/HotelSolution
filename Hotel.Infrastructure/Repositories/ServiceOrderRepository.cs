using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel.Infrastructure.Repositories
{
    public class ServiceOrderRepository(HotelDbContext context) : IServiceOrderRepository
    {
        private readonly HotelDbContext _context = context;

        public async Task<List<ServiceOrder>> ListAsync()
        {
            return await _context.ServiceOrders
                .Include(o => o.Service)
                .Include(o => o.Reservation)
                .ToListAsync();
        }

        public async Task<ServiceOrder?> GetByIdAsync(Guid id)
        {
            return await _context.ServiceOrders
                .Include(o => o.Service)
                .Include(o => o.Reservation)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<ServiceOrder>> GetByReservationIdAsync(Guid reservationId)
        {
            return await _context.ServiceOrders
                .Include(o => o.Service)
                .Where(o => o.ReservationId == reservationId)
                .ToListAsync();
        }

        public async Task AddAsync(ServiceOrder order)
        {
            await _context.ServiceOrders.AddAsync(order);
        }

        public void Update(ServiceOrder order)
        {
            _context.ServiceOrders.Update(order);
        }

        public void Delete(ServiceOrder order)
        {
            _context.ServiceOrders.Remove(order);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

