using Helpdesk.Api.DTOs;
using Helpdesk.Api.Entities;
using Helpdesk.Api.Models.Users;
using Helpdesk.Api.Repositories.Interfaces;
using Helpdesk.Api.Services.Interfaces;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;

namespace Helpdesk.Api.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo) { _repo = repo; }

        public async Task<(List<UserModel> data, int total)> GetAllAsync(int page, int size, string? search, bool? isActive)
        {
            var list = await _repo.GetAllAsync(page, size, search, isActive);
            var total = await _repo.CountAsync(search, isActive);
            return (list.Select(Map).ToList(), total);
        }

        public async Task<UserModel?> GetByIdAsync(ulong id)
        {
            var e = await _repo.GetByIdAsync(id);
            return e == null ? null : Map(e);
        }

        public async Task<UserModel> CreateAsync(UserCreateDto dto)
        {
            var entity = new UserEntity
            {
                email = dto.email.Trim(),
                fullName = dto.fullName.Trim(),
                isActive = dto.isActive ?? true,
                passwordHash = string.IsNullOrWhiteSpace(dto.password) ? null : Hash(dto.password)
            };
            var created = await _repo.CreateAsync(entity);
            return Map(created);
        }

        public async Task<UserModel?> UpdateAsync(ulong id, UserUpdateDto dto)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return null;

            if (!string.IsNullOrWhiteSpace(dto.fullName)) e.fullName = dto.fullName.Trim();
            if (dto.isActive.HasValue) e.isActive = dto.isActive.Value;
            if (!string.IsNullOrWhiteSpace(dto.password)) e.passwordHash = Hash(dto.password);

            await _repo.UpdateAsync(e);
            return Map(e);
        }

        public Task DeleteAsync(ulong id) => _repo.DeleteAsync(id);

        private static UserModel Map(UserEntity e) => new()
        {
            id = e.id,
            email = e.email,
            fullName = e.fullName,
            isActive = e.isActive,
            createdAt = e.createdAt,
            updatedAt = e.updatedAt
        };

        private static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            var hashed = KeyDerivation.Pbkdf2(password, salt, KeyDerivationPrf.HMACSHA256, 10000, 32);
            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hashed)}";
        }
    }
}
