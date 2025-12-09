using TechStoreAPI.Data;
using TechStoreAPI.Models;
using Microsoft.EntityFrameworkCore;
namespace TechStoreAPI.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;
        public UserService(AppDbContext context)
        {
            _context = context;
        }

        //Crear un usuario
        public async Task<User> CreateUser(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        //Obtener un usuario
        public async Task<List<User>> GetUsers() => await _context.Users.ToListAsync();

        //Obtener un usuario por Id
        public async Task<User?> GetUserId(int id) => await _context.Users.FindAsync(id);


        public async Task<User?> Login(string email, string password)
        { 
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

            if (user == null)
            { 
                return null;
            }

           if(user.Password != password)
                return null;
              
           return user;
        }

    }
}
