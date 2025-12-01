using Hotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hotel.Application.Interfaces
{
    public interface IServiceOrderRepository
    {
        Task<List<ServiceOrder>> ListAsync();
        Task<ServiceOrder?> GetByIdAsync(Guid id);
        Task<List<ServiceOrder>> GetByReservationIdAsync(Guid reservationId);
        Task AddAsync(ServiceOrder order);
        void Update(ServiceOrder order);
        void Delete(ServiceOrder order);
        Task SaveChangesAsync();
    }
}
