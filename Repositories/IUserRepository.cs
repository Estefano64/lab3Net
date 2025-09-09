using Lab3UlisesSoto.Models;

namespace Lab3UlisesSoto.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<IEnumerable<User>> GetUsersWithRolesAsync();
        Task<IEnumerable<User>> GetUsersByRoleAsync(int roleId);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByCodigoEstudianteAsync(string codigo);
        Task<User?> GetUserWithRoleByIdAsync(int id);
        Task<bool> EmailExistsAsync(string email);
    }
}