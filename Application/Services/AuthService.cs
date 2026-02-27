using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Application.Services
{
    public class AuthService(IUnitOfWork unitOfWork, IConfiguration config, ILogger<AuthService> logger, IMapper mapper) : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IConfiguration _config = config;
        private readonly ILogger<AuthService> _logger = logger;
        private readonly IMapper _mapper = mapper;

        public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO request)
        {
            request.Email = request.Email.ToLower();
            var existing = await _unitOfWork.Users.FindAsync(u => u.Email == request.Email);

            if (existing.Any())
            {
                _logger.LogWarning("Registration failed. Email already exists: {Email}", request.Email);
                throw new InvalidOperationException("Email already exists");
            }

            var user = _mapper.Map<User>(request);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.CompleteAsync();
            _logger.LogInformation("User registered successfully: {Email}", user.Email);

            return GenerateToken(user);
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginDTO request)
        {
            var user = await _unitOfWork.Users.GetCurrentUserAsync(request.Email.ToLower());

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                _logger.LogWarning("Invalid login attempt for email: {Email}", request.Email);
                throw new UnauthorizedAccessException("Invalid credentials");
            }

            return GenerateToken(user);
        }

        private AuthResponseDTO GenerateToken(User user)
        {
            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Secret"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddMinutes(5), signingCredentials: creds);
            var jwt = new JwtSecurityTokenHandler().WriteToken(token);
            AuthResponseDTO accessToken = new() { AccessToken = jwt };

            return accessToken;
        }
    }
}
