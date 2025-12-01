using System.ComponentModel.DataAnnotations;

namespace Hotel.Application.DTOs.Services
{
    public class CreateServiceDto
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
    }
}
