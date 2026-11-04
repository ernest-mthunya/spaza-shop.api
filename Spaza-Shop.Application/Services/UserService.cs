using System;
using System.Threading;
using System.Threading.Tasks;
using Spaza_Shop.Application.Common;
using Spaza_Shop.Application.Users;
using Spaza_Shop.Domain.Users;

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
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        // Mock database collection for demonstration purposes until EF Core is hooked up
        private static readonly System.Collections.Generic.List<UserEntity> _users = [];

        public UserService(IJwtTokenGenerator jwtTokenGenerator)
        {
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

            if (_users.Exists(u => u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase)))
            {
                return Result<UserRegistrationResponse>.Conflict("A user with this email already exists.");
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var userEntity = new UserEntity
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                PasswordHash = passwordHash,
                FirstName = request.FirstName,
                LastName = request.LastName
            };

            _users.Add(userEntity);
            await Task.CompletedTask;

            return Result<UserRegistrationResponse>.Success(
                new UserRegistrationResponse(userEntity.Id, userEntity.Email)
            );
        }

        public async Task<Result<AuthResponse>> LoginAsync(
            UserLoginRequest request,
            CancellationToken cancellationToken)
        {
            var user = _users.Find(u => u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase));

            if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return Result<AuthResponse>.BadRequest("Invalid email or password.");
            }

            var token = _jwtTokenGenerator.GenerateToken(user);
            await Task.CompletedTask;

            return Result<AuthResponse>.Success(new AuthResponse(user.Id, user.Email, token));
        }
    }
}