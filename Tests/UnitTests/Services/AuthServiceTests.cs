using Application.DTOs;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using System.Linq.Expressions;

namespace UnitTests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
        private readonly Mock<IMapper> _mapperMock = new();
        private readonly Mock<ILogger<AuthService>> _loggerMock = new();
        private readonly IConfiguration _configuration;

        public AuthServiceTests()
        {
            var inMemorySettings = new Dictionary<string, string>
            {
                { "Jwt:Secret", "THIS_IS_A_SUPER_SECRET_KEY_12345" }
            };

            _configuration = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings!).Build();
        }

        [Fact]
        public async Task RegisterAsync_Should_ReturnToken_When_EmailNotExists()
        {
            var request = new RegisterDTO
            {
                Email = "test@ufh.ac.za",
                Password = "1234"
            };

            _unitOfWorkMock.Setup(x => x.Users.FindAsync(It.IsAny<Expression<Func<User, bool>>>())).ReturnsAsync([]);

            _mapperMock.Setup(m => m.Map<User>(request)).Returns(new User { Email = request.Email });

            var service = CreateService();

            var result = await service.RegisterAsync(request);

            Assert.NotNull(result);
            Assert.False(string.IsNullOrEmpty(result.AccessToken));
        }

        [Fact]
        public async Task RegisterAsync_Should_ThrowException_When_EmailExists()
        {
            var request = new RegisterDTO
            {
                Email = "test@ufh.ac.za",
                Password = "1234"
            };

            _unitOfWorkMock.Setup(x => x.Users.FindAsync(It.IsAny<Expression<Func<User, bool>>>())).ReturnsAsync([new()]);

            var service = CreateService();

            await Assert.ThrowsAsync<InvalidOperationException>(() => service.RegisterAsync(request));
        }

        [Fact]
        public async Task LoginAsync_Should_ThrowUnauthorized_When_InvalidPassword()
        {
            var request = new LoginDTO
            {
                Email = "test@ufh.ac.za",
                Password = "wrong"
            };

            var user = new User
            {
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct")
            };

            _unitOfWorkMock.Setup(x => x.Users.GetCurrentUserAsync(It.IsAny<string>())).ReturnsAsync(user);

            var service = CreateService();

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.LoginAsync(request));
        }

        [Fact]
        public async Task LoginAsync_Should_ThrowUnauthorized_When_UserNotFound()
        {
            _unitOfWorkMock.Setup(x => x.Users.GetCurrentUserAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

            var service = CreateService();

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.LoginAsync(
                    new LoginDTO
                    {
                        Email = "test@ufh.ac.za",
                        Password = "1234"
                    })
            );
        }

        [Fact]
        public async Task LoginAsync_Should_ReturnToken_When_CredentialsAreValid()
        {
            var request = new LoginDTO
            {
                Email = "test@ufh.ac.za",
                Password = "correct"
            };

            var user = new User
            {
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct")
            };

            _unitOfWorkMock.Setup(x => x.Users.GetCurrentUserAsync(It.IsAny<string>())).ReturnsAsync(user);

            var service = CreateService();

            var result = await service.LoginAsync(request);

            Assert.NotNull(result);
            Assert.False(string.IsNullOrEmpty(result.AccessToken));
        }

        [Fact]
        public async Task LoginAsync_Should_ThrowArgumentNullException_When_PasswordHashIsNull()
        {
            var user = new User
            {
                Email = "test@test.com",
                PasswordHash = null
            };

            _unitOfWorkMock.Setup(x => x.Users.GetCurrentUserAsync(It.IsAny<string>())).ReturnsAsync(user);

            var service = CreateService();

            await Assert.ThrowsAsync<ArgumentNullException>(
                () => service.LoginAsync(
                    new LoginDTO { Email = "test@test.com", Password = "1234" }
                )
            );
        }

        private AuthService CreateService()
        {
            return new AuthService(
                _unitOfWorkMock.Object,
                _configuration,
                _loggerMock.Object,
                _mapperMock.Object
            );
        }
    }
}