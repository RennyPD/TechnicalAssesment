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

        public AuthService(AppDbContext context, IValidator<RegisterRequest> validator)
        {
            _context = context;
            _validator = validator;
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

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return new RegisterResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                AccessToken = "dummy-token" // Replace with actual token generation logic
            };
        }

        public Task<string> LoginAsync(LoginRequest request)
        {
            throw new NotImplementedException();
        }

    }
}
