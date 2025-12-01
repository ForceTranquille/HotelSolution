using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Application.DTOs.Services
{
    public class ServiceOrderResponseDto
    {
        public Guid Id { get; set; }
        public Guid ServiceId { get; set; }
        public Guid ReservationId { get; set; }
        public int Quantity { get; set; }
    }
}
