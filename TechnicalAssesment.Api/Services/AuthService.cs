using TechnicalAssesment.Api.Data;
using TechnicalAssesment.Api.Interfaces;
using FluentValidation;
using TechnicalAssesment.Api.DTOs;
using Microsoft.EntityFrameworkCore;
using TechnicalAssesment.Api.Models;


namespace TechnicalAssesment.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IValidator<RegisterRequest> _validator;
        private readonly IJwtService _jwtService;

        public AuthService(AppDbContext context, IValidator<RegisterRequest> validator, IJwtService jwtService)
        {
            _context = context;
            _validator = validator;
            _jwtService = jwtService;
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
        {
            var result = await _validator.ValidateAsync(request);
            
            if (!result.IsValid)
            {
                throw new ValidationException(result.Errors);
            }

            var email = request.Email.Trim().ToLowerInvariant();

            bool exists = await _context.Users.AnyAsync(u => u.Email == email);

            if (exists)
            {
                throw new ValidationException("Email already exists.");
            }

            var user = new User
            {
                Name = request.Name.Trim(),
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            var userToken = _jwtService.GenerateToken(user);

            _context.Users.Add(user);
            _context.UserTokens.Add(userToken);

            await _context.SaveChangesAsync();

            return new RegisterResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                AccessToken = userToken.Token
            };
        }

        public async Task<string> LoginAsync(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                throw new UnauthorizedAccessException("Invalid credentials.");
            }

            var email = request.Email.Trim().ToLowerInvariant();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null) {
                throw new UnauthorizedAccessException("Invalid credentials.");
            }

            bool isValid = BCrypt.Net.BCrypt.Verify(
                request.Password,
                user.PasswordHash
            );

            if (!isValid) {
                throw new UnauthorizedAccessException("Invalid credentials.");
            }

            var userToken = _jwtService.GenerateToken(user);

            _context.UserTokens.Add(userToken);

            await _context.SaveChangesAsync();

            return userToken.Token;

        }

    }
}
