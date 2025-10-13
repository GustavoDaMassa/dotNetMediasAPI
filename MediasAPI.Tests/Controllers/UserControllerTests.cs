using AutoMapper;
using MediasAPI.Controllers;
using MediasAPI.Dtos;
using MediasAPI.Dtos;
using MediasAPI.Models;
using MediasAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediasAPI.Tests.Controllers
{
    public class UserControllerTests
    {
        private readonly Mock<IUserService> _mockUserService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly UserController _controller;

        public UserControllerTests()
        {
            _mockUserService = new Mock<IUserService>();
            _mockMapper = new Mock<IMapper>();
            _controller = new UserController(_mockUserService.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task ShowUsers_WhenUsersExist_ReturnsOkResultWithUsers()
        {
            // Arrange
            var users = new List<User> { new User { Id = 1, Name = "User 1", Email = "user1@test.com" } };
            var userDtos = new List<UserDTO> { new UserDTO { Id = 1, Name = "User 1", Email = "user1@test.com" } };

            _mockUserService.Setup(s => s.ListUsers()).ReturnsAsync(users);
            _mockMapper.Setup(m => m.Map<IEnumerable<UserDTO>>(users)).Returns(userDtos);

            // Act
            var result = await _controller.ShowUsers();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedDtos = Assert.IsAssignableFrom<IEnumerable<UserDTO>>(okResult.Value);
            Assert.Equal(userDtos, returnedDtos);
        }

        [Fact]
        public async Task CreateUser_ValidInput_ReturnsOkResultWithUser()
        {
            // Arrange
            var logOnDto = new LogOnDTO { Name = "New User", Email = "new@test.com", Password = "password" };
            var user = new User { Id = 1, Name = "New User", Email = "new@test.com" };
            var userDto = new UserDTO { Id = 1, Name = "New User", Email = "new@test.com" };

            _mockUserService.Setup(s => s.Create(logOnDto)).ReturnsAsync(user);
            _mockMapper.Setup(m => m.Map<UserDTO>(user)).Returns(userDto);

            // Act
            var result = await _controller.CreateUser(logOnDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(userDto, okResult.Value);
        }

        [Fact]
        public async Task UpdateName_ValidInput_ReturnsOkResultWithUpdatedUser()
        {
            // Arrange
            var userId = 1L;
            var nameDto = new StringRequestDTO { String = "Updated Name" };
            var updatedUser = new User { Id = userId, Name = "Updated Name" };
            var updatedUserDto = new UserDTO { Id = userId, Name = "Updated Name" };

            _mockUserService.Setup(s => s.UpdateName(userId, nameDto)).ReturnsAsync(updatedUser);
            _mockMapper.Setup(m => m.Map<UserDTO>(updatedUser)).Returns(updatedUserDto);

            // Act
            var result = await _controller.UpdateName(userId, nameDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(updatedUserDto, okResult.Value);
        }

        [Fact]
        public async Task DeleteUser_ExistingUser_ReturnsOkResultWithDeletedUser()
        {
            // Arrange
            var userId = 1L;
            var deletedUser = new User { Id = userId, Name = "Deleted User" };
            var deletedUserDto = new UserDTO { Id = userId, Name = "Deleted User" };

            _mockUserService.Setup(s => s.DeleteUser(userId)).ReturnsAsync(deletedUser);
            _mockMapper.Setup(m => m.Map<UserDTO>(deletedUser)).Returns(deletedUserDto);

            // Act
            var result = await _controller.DeleteUser(userId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(deletedUserDto, okResult.Value);
        }

        [Fact]
        public async Task FindUser_NonExistingUser_ReturnsNotFound()
        {
            // Arrange
            _mockUserService.Setup(s => s.FindUserByEmail(It.IsAny<string>())).ReturnsAsync((User)null);

            // Act
            var result = await _controller.FindUser("nonexistent@test.com");

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}