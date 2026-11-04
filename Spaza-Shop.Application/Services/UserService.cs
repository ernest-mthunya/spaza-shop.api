using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Spaza_Shop.Application.Common;
using Spaza_Shop.Application.Users;
using Spaza_Shop.Domain.Users;
using Spaza_Shop.Infrastructure.Data;

namespace Spaza_Shop.Application.Services
{
    public interface IUserService
    {
        Task<Result<UserRegistrationResponse>> RegisterUserAsync(
            UserRegistrationRequest request,
            CancellationToken cancellationToken);

        Task<Result<AuthResponse>> LoginAsync(
            UserLoginRequest request,
            CancellationToken cancellationToken);
    }

    public class UserService : IUserService
    {
        private readonly SpazaShopDbContext _context;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly PasswordHasher<UserEntity> _passwordHasher = new();

        public UserService(SpazaShopDbContext context, IJwtTokenGenerator jwtTokenGenerator)
        {
            _context = context;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<Result<UserRegistrationResponse>> RegisterUserAsync(
            UserRegistrationRequest request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            {
                return Result<UserRegistrationResponse>.BadRequest("Email and password are required.");
            }

            var emailExists = await _context.Users
                .AnyAsync(u => u.Email.ToLower() == request.Email.ToLower(), cancellationToken);

            if (emailExists)
            {
                return Result<UserRegistrationResponse>.Conflict("A user with this email already exists.");
            }

            var userEntity = new UserEntity
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PasswordHash = string.Empty
            };

            userEntity.PasswordHash = _passwordHasher.HashPassword(userEntity, request.Password);

            await _context.Users.AddAsync(userEntity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<UserRegistrationResponse>.Success(
                new UserRegistrationResponse(userEntity.Id, userEntity.Email)
            );
        }

        public async Task<Result<AuthResponse>> LoginAsync(
            UserLoginRequest request,
            CancellationToken cancellationToken)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower(), cancellationToken);

            if (user is null)
            {
                return Result<AuthResponse>.BadRequest("Invalid email or password.");
            }

            var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return Result<AuthResponse>.BadRequest("Invalid email or password.");
            }

            var token = _jwtTokenGenerator.GenerateToken(user);

            return Result<AuthResponse>.Success(
                new AuthResponse(user.Id, user.Email, token)
            );
        }
    }
}