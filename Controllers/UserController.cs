using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using MediasAPI.Dtos;
using MediasAPI.Models;
using MediasAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediasAPI.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public UserController(IUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

        /// <summary>
        /// Lists all users. (Requires admin privileges in a production environment)
        /// </summary>
        [HttpGet("list")]
        public async Task<ActionResult<IEnumerable<UserDTO>>> ShowUsers()
        {
            try
            {
                Console.WriteLine("Controller");
                var users = await _userService.ListUsers();
                var usersDto = _mapper.Map<IEnumerable<UserDTO>>(users);
                return Ok(usersDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }
        }

        /// <summary>
        /// Registers a new user.
        /// </summary>
        [AllowAnonymous]
        [HttpPost("create")]
        public async Task<ActionResult<UserDTO>> CreateUser([FromBody] LogOnDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userService.Create(dto);
            var userDto = _mapper.Map<UserDTO>(user);
            return Ok(userDto);
        }

        /// <summary>
        /// Updates a user's name.
        /// </summary>
        [HttpPatch("update/name/{id}")]
        public async Task<ActionResult<UserDTO>> UpdateName(long id, [FromBody] StringRequestDTO nameDto)
        {
            var userIdFromToken = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdFromToken != id.ToString())
            {
                return Forbid("Você não tem permissão para modificar outro usuário.");
            }

            var updatedUser = await _userService.UpdateName(id, nameDto);
            var userDto = _mapper.Map<UserDTO>(updatedUser);
            return Ok(userDto);
        }

        /// <summary>
        /// Updates a user's email.
        /// </summary>
        [HttpPatch("update/email/{id}")]
        public async Task<ActionResult<UserDTO>> UpdateEmail(long id, [FromBody] EmailUpdateDTO emailDto)
        {
            var userIdFromToken = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdFromToken != id.ToString())
            {
                return Forbid("Você não tem permissão para modificar outro usuário.");
            }

            var updatedUser = await _userService.UpdateEmail(id, emailDto);
            var userDto = _mapper.Map<UserDTO>(updatedUser);
            return Ok(userDto);
        }

        /// <summary>
        /// Deletes a user.
        /// </summary>
        [HttpDelete("delete/{id}")]
        public async Task<ActionResult<UserDTO>> DeleteUser(long id)
        {
            var userIdFromToken = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdFromToken != id.ToString())
            {
                return Forbid("Você não tem permissão para deletar outro usuário.");
            }

            var deletedUser = await _userService.DeleteUser(id);
            var userDto = _mapper.Map<UserDTO>(deletedUser);
            return Ok(userDto);
        }

        /// <summary>
        /// Finds a user by their email address.
        /// </summary>
        [HttpGet("find/{email}")]
        public async Task<ActionResult<UserDTO>> FindUser(string email)
        {
            var user = await _userService.FindUserByEmail(email);
            if (user == null)
                return NotFound();

            var userDto = _mapper.Map<UserDTO>(user);
            return Ok(userDto);
        }
    }
}
