
using MediasAPI.Data;
using MediasAPI.Dtos;
using MediasAPI.Exceptions;
using MediasAPI.Models;
using MediasAPI.Services.Impl;
using MediasAPI.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace MediasAPI.Tests.Services.Implementations
{
    public class UserServiceImplTests
    {
        private readonly DbContextOptions<AppDbContext> _dbContextOptions;
        private readonly Mock<ICourseService> _mockCourseService;
        private readonly Mock<IPasswordHasher<User>> _mockPasswordHasher;

        public UserServiceImplTests()
        {
            _dbContextOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _mockCourseService = new Mock<ICourseService>();
            _mockPasswordHasher = new Mock<IPasswordHasher<User>>();
        }

        private AppDbContext CreateContext() => new AppDbContext(_dbContextOptions);

        [Fact]
        public async Task Create_ShouldCreateAndReturnUser_WhenEmailIsUnique()
        {
            // Arrange
            await using var context = CreateContext();
            var service = new UserServiceImpl(context, _mockCourseService.Object, _mockPasswordHasher.Object);
            var logOnDto = new LogOnDTO { Name = "Test User", Email = "test@example.com", Password = "password" };

            _mockPasswordHasher.Setup(h => h.HashPassword(It.IsAny<User>(), It.IsAny<string>())).Returns("hashed_password");

            // Act
            var result = await service.Create(logOnDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(logOnDto.Name, result.Name);
            Assert.Equal(logOnDto.Email, result.Email);
            Assert.Equal("hashed_password", result.PasswordHash);

            var userInDb = await context.Users.FindAsync(result.Id);
            Assert.NotNull(userInDb);
        }

        [Fact]
        public async Task Create_ShouldThrowDataIntegrityException_WhenEmailExists()
        {
            // Arrange
            await using var context = CreateContext();
            var existingUser = new User { Name = "Existing User", Email = "test@example.com", PasswordHash = "p" };
            context.Users.Add(existingUser);
            await context.SaveChangesAsync();

            var service = new UserServiceImpl(context, _mockCourseService.Object, _mockPasswordHasher.Object);
            var logOnDto = new LogOnDTO { Name = "Test User", Email = "test@example.com", Password = "password" };

            // Act & Assert
            await Assert.ThrowsAsync<DataIntegrityException>(() => service.Create(logOnDto));
        }

        [Fact]
        public async Task UpdateName_ShouldUpdateUserName_WhenUserExists()
        {
            // Arrange
            await using var context = CreateContext();
            var user = new User { Id = 1, Name = "Old Name", Email = "test@example.com", PasswordHash = "p" };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var service = new UserServiceImpl(context, _mockCourseService.Object, _mockPasswordHasher.Object);
            var nameDto = new StringRequestDTO { String = "New Name" };

            // Act
            var result = await service.UpdateName(1, nameDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("New Name", result.Name);

            var userInDb = await context.Users.FindAsync(1L);
            Assert.Equal("New Name", userInDb.Name);
        }

        [Fact]
        public async Task UpdateName_ShouldThrowNotFoundArgumentException_WhenUserDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();
            var service = new UserServiceImpl(context, _mockCourseService.Object, _mockPasswordHasher.Object);
            var nameDto = new StringRequestDTO { String = "New Name" };

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundArgumentException>(() => service.UpdateName(99, nameDto));
        }

        [Fact]
        public async Task UpdateEmail_ShouldUpdateUserEmail_WhenUserAndEmailAreValid()
        {
            // Arrange
            await using var context = CreateContext();
            var user = new User { Id = 1, Name = "Test", Email = "old@example.com", PasswordHash = "p" };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var service = new UserServiceImpl(context, _mockCourseService.Object, _mockPasswordHasher.Object);
            var emailDto = new EmailUpdateDTO { Email = "new@example.com" };

            // Act
            var result = await service.UpdateEmail(1, emailDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("new@example.com", result.Email);
        }

        [Fact]
        public async Task UpdateEmail_ShouldThrowNotFoundArgumentException_WhenUserDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();
            var service = new UserServiceImpl(context, _mockCourseService.Object, _mockPasswordHasher.Object);
            var emailDto = new EmailUpdateDTO { Email = "new@example.com" };

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundArgumentException>(() => service.UpdateEmail(99, emailDto));
        }

        [Fact]
        public async Task UpdateEmail_ShouldThrowDataIntegrityException_WhenEmailIsAlreadyTaken()
        {
            // Arrange
            await using var context = CreateContext();
            var user1 = new User { Id = 1, Name = "User1", Email = "user1@example.com", PasswordHash = "p" };
            var user2 = new User { Id = 2, Name = "User2", Email = "user2@example.com", PasswordHash = "p" };
            context.Users.AddRange(user1, user2);
            await context.SaveChangesAsync();

            var service = new UserServiceImpl(context, _mockCourseService.Object, _mockPasswordHasher.Object);
            var emailDto = new EmailUpdateDTO { Email = "user2@example.com" }; // Trying to take user2's email

            // Act & Assert
            await Assert.ThrowsAsync<DataIntegrityException>(() => service.UpdateEmail(1, emailDto));
        }

        [Fact]
        public async Task DeleteUser_ShouldRemoveUser_WhenUserExists()
        {
            // Arrange
            await using var context = CreateContext();
            var user = new User { Id = 1, Name = "Test", Email = "test@example.com", PasswordHash = "p" };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var service = new UserServiceImpl(context, _mockCourseService.Object, _mockPasswordHasher.Object);

            // Act
            var result = await service.DeleteUser(1);

            // Assert
            Assert.NotNull(result);
            var userInDb = await context.Users.FindAsync(1L);
            Assert.Null(userInDb);
        }

        [Fact]
        public async Task DeleteUser_ShouldThrowNotFoundArgumentException_WhenUserDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();
            var service = new UserServiceImpl(context, _mockCourseService.Object, _mockPasswordHasher.Object);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundArgumentException>(() => service.DeleteUser(99));
        }

        [Fact]
        public async Task ListUsers_ShouldReturnAllUsers()
        {
            // Arrange
            await using var context = CreateContext();
            context.Users.AddRange(
                new User { Name = "User1", Email = "u1@e.com", PasswordHash = "p" },
                new User { Name = "User2", Email = "u2@e.com", PasswordHash = "p" }
            );
            await context.SaveChangesAsync();
            var service = new UserServiceImpl(context, _mockCourseService.Object, _mockPasswordHasher.Object);

            // Act
            var result = await service.ListUsers();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task FindUserByEmail_ShouldReturnUser_WhenEmailExists()
        {
            // Arrange
            await using var context = CreateContext();
            var email = "test@example.com";
            var user = new User { Name = "Test", Email = email, PasswordHash = "p" };
            context.Users.Add(user);
            await context.SaveChangesAsync();
            var service = new UserServiceImpl(context, _mockCourseService.Object, _mockPasswordHasher.Object);

            // Act
            var result = await service.FindUserByEmail(email);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(email, result.Email);
        }

        [Fact]
        public async Task FindUserByEmail_ShouldThrowNotFoundArgumentException_WhenEmailDoesNotExist()
        {
            // Arrange
            await using var context = CreateContext();
            var service = new UserServiceImpl(context, _mockCourseService.Object, _mockPasswordHasher.Object);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundArgumentException>(() => service.FindUserByEmail("nonexistent@example.com"));
        }
    }
}
