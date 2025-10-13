using MediasAPI.Controllers;
using MediasAPI.Dtos;
using MediasAPI.Models;
using MediasAPI.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MediasAPI.Tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IUserService> _mockUserService;
        private readonly Mock<IPasswordHasher<User>> _mockPasswordHasher;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _mockUserService = new Mock<IUserService>();
            _mockPasswordHasher = new Mock<IPasswordHasher<User>>();

            // Simula a configuração para o JWT
            var inMemorySettings = new Dictionary<string, string> {
                {"JwtSettings:SecretKey", "SuaChaveSecretaSuperSeguraParaGerarTokensValidos123456"},
                {"JwtSettings:Issuer", "MediasAPI"},
                {"JwtSettings:Audience", "MediasAPI.Users"},
            };

            IConfiguration mockConfiguration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();

            _controller = new AuthController(_mockUserService.Object, _mockPasswordHasher.Object, mockConfiguration);
        }

        [Fact]
        public async Task Login_WithValidCredentials_ReturnsOkWithToken()
        {
            // Arrange
            var loginDto = new LogOnDTO { Email = "test@test.com", Password = "password" };
            var user = new User { Id = 1, Email = "test@test.com", PasswordHash = "hashed_password" };

            _mockUserService.Setup(s => s.FindUserByEmail(loginDto.Email)).ReturnsAsync(user);
            _mockPasswordHasher.Setup(p => p.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password))
                .Returns(PasswordVerificationResult.Success);

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = okResult.Value;
            Assert.NotNull(returnValue);
            Assert.NotNull(returnValue.GetType().GetProperty("token"));
        }

        [Fact]
        public async Task Login_WithInvalidEmail_ReturnsUnauthorized()
        {
            // Arrange
            var loginDto = new LogOnDTO { Email = "wrong@test.com", Password = "password" };
            _mockUserService.Setup(s => s.FindUserByEmail(loginDto.Email)).ReturnsAsync((User)null);

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task Login_WithInvalidPassword_ReturnsUnauthorized()
        {
            // Arrange
            var loginDto = new LogOnDTO { Email = "test@test.com", Password = "wrong_password" };
            var user = new User { Id = 1, Email = "test@test.com", PasswordHash = "hashed_password" };

            _mockUserService.Setup(s => s.FindUserByEmail(loginDto.Email)).ReturnsAsync(user); // Corrigido para retornar o usuário
            _mockPasswordHasher.Setup(p => p.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password))
                .Returns(PasswordVerificationResult.Failed);

            // Act
            var result = await _controller.Login(loginDto);

            // Assert
            Assert.IsType<UnauthorizedObjectResult>(result);
        }
    }
}