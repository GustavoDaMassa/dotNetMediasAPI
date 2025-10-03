using MediasAPI.Dtos;
using MediasAPI.Models;
using MediasAPI.Services.Interfaces;
using MediasAPI.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediasAPI.Data;

namespace MediasAPI.Services.Impl
{
    public class UserServiceImpl : IUserService
    {
        private readonly AppDbContext _context;
        private readonly ICourseService _courseService;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserServiceImpl(AppDbContext context, ICourseService courseService, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _courseService = courseService;
            _passwordHasher = passwordHasher;
        }

        public async Task<User> Create(LogOnDTO dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                throw new DataIntegrityException(dto.Email);

            var newUser = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = _passwordHasher.HashPassword(null, dto.Password)
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            return newUser;
        }

        public async Task<User> UpdateName(long id, StringRequestDTO nameDto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) throw new NotFoundArgumentException($"User Id {id} not found");

            user.Name = nameDto.String;
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> UpdateEmail(long id, EmailUpdateDTO emailDto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) throw new NotFoundArgumentException($"User Id {id} not found");

            if (await _context.Users.AnyAsync(u => u.Email == emailDto.Email))
                throw new DataIntegrityException(emailDto.Email);

            user.Email = emailDto.Email;
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> DeleteUser(long id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) throw new NotFoundArgumentException($"User Id {id} not found");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<IEnumerable<User>> ListUsers()
        {   
            Console.WriteLine("Service");
            return await _context.Users.ToListAsync();
        }

        public async Task<User> FindUserByEmail(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) throw new NotFoundArgumentException($"User email {email} not found");
            return user;
        }
    }
}
