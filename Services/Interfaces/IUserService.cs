using MediasAPI.Dtos;
using MediasAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediasAPI.Services.Interfaces
{
    public interface IUserService
    {
        Task<User> Create(LogOnDTO dto);

        Task<User> UpdateName(long id, StringRequestDTO nameDto);

        Task<User> UpdateEmail(long id, EmailUpdateDTO emailDto);

        Task<User> DeleteUser(long id);

        Task<IEnumerable<User>> ListUsers();

        Task<User> FindUserByEmail(string email);
    }
}
