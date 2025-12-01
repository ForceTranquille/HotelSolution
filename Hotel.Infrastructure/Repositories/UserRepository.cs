using Hotel.Application.Interfaces;
using Hotel.Domain.Entities;
using Hotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hotel.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly HotelDbContext _context;

        public UserRepository(HotelDbContext context)
        {
            _context = context;
        }

        // Lister tous les utilisateurs
        public async Task<List<User>> ListAsync()
        {
            return await _context.Users.ToListAsync();
        }

        // Obtenir un utilisateur par ID
        public async Task<User?> GetByIdAsync(Guid id)
        {
            return await _context.Users.FindAsync(id);
        }

        // Obtenir un utilisateur par email
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        // Ajouter un nouvel utilisateur
        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        // Mettre à jour un utilisateur
        public void Update(User user)
        {
            _context.Users.Update(user);
        }

        // Supprimer un utilisateur
        public void Delete(User user)
        {
            _context.Users.Remove(user);
        }

        // Sauvegarder les changements
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
