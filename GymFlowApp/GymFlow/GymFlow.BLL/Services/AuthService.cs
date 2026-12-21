using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using GymFlow.BLL.DTOs;
using GymFlow.BLL.DTOs.Auth;
using GymFlow.BLL.Helpers;
using GymFlow.DAL.Model;
using GymFlow.DAL.Repositories;
using Microsoft.IdentityModel.Tokens;

namespace GymFlow.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;
        private readonly IMapper _mapper;
        private readonly JwtSettings _jwt;

        public AuthService(IUserRepository users, IMapper mapper, JwtSettings jwt)
        {
            _users = users;
            _mapper = mapper;
            _jwt = jwt;
        }

        public Task<UserDto> RegisterAsync(RegisterDto dto) =>
            CreateAsync(dto.FullName, dto.Email, dto.Password, UserRole.Member);

        public Task<UserDto> RegisterTrainerAsync(RegisterTrainerDto dto) =>
            CreateAsync(dto.FullName, dto.Email, dto.Password, UserRole.Trainer);

        public async Task<string> LoginAsync(LoginDto dto)
        {
            var user = await _users.GetByEmailAsync(dto.Email.Trim().ToLowerInvariant());
            if (user == null || !PasswordHasher.Verify(dto.Password, user.PasswordHash))
                throw new AppException(401, "Invalid email or password.");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var token = new JwtSecurityToken(_jwt.Issuer, _jwt.Audience, claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<UserDto> CreateAsync(string fullName, string email, string password, UserRole role)
        {
            email = email.Trim().ToLowerInvariant();
            if (await _users.GetByEmailAsync(email) != null)
                throw new AppException(409, "Email is already registered.");

            var user = new User
            {
                FullName = fullName.Trim(),
                Email = email,
                PasswordHash = PasswordHasher.Hash(password),
                Role = role
            };
            await _users.AddAsync(user);
            return _mapper.Map<UserDto>(user);
        }
    }
}
