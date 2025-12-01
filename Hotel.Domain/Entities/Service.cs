using System;

namespace Hotel.Domain.Entities
{
    public class Service
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;       // Nom du service, ex : "Room Service"
        public decimal Price { get; set; }              // Prix par unité
        public string? Description { get; set; }        // Description optionnelle

        // Relations
        public List<ServiceOrder> Orders { get; set; } = new();
    }
}
