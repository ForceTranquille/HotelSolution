using Hotel.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hotel.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> ListAsync();                 // Lister tous les utilisateurs
        Task<User?> GetByIdAsync(Guid id);           // Obtenir un utilisateur par ID
        Task<User?> GetByEmailAsync(string email);   // Obtenir un utilisateur par email
        Task AddAsync(User user);                    // Ajouter un nouvel utilisateur
        void Update(User user);                      // Mettre à jour un utilisateur
        void Delete(User user);                      // Supprimer un utilisateur
        Task SaveChangesAsync();                     // Sauvegarder les changements
    }
}
