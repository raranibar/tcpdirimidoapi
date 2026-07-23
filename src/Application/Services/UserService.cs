using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Mapster;

namespace Application.Services
{
    public class UserService
    {
        private readonly IAppDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtGenerator;
        
        public UserService(IAppDbContext context, IPasswordHasher passwordHasher, IJwtTokenGenerator jwtGenerator)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _jwtGenerator = jwtGenerator;
        }

        public async Task<UserResponseDto> CreateUserAsync(CreateUserRequestDto request)
        {
            var personExists = await _context.People.AnyAsync(p => p.Id == request.PersonId);
            if (!personExists)
                throw new Exception("La persona especificada no existe.");

            var userExists = await _context.Users.AnyAsync(u => u.Username == request.Username);
            if (userExists)
                throw new Exception("El nombre de usuario ya está registrado.");
            
            if (request.RoleIds == null || !request.RoleIds.Any())
                throw new Exception("Debe asignar al menos un rol al usuario.");

            // Validar que los IDs de roles existan y estén habilitados
            var existingRoles = await _context.Roles
                .Where(r => request.RoleIds.Contains(r.Id) && r.Enabled)
                .ToListAsync();
            
            if (existingRoles.Count != request.RoleIds.Distinct().Count())
                throw new Exception("Uno o más roles especificados no existen o están deshabilitados.");

            var user = new User
            {
                PersonId = request.PersonId,
                Username = request.Username,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                Enabled = true,
                CreatedAt = DateTime.UtcNow
            };

            // Asignar los roles a la relación intermedia
            foreach (var role in existingRoles)
            {
                user.UserRoles.Add(new UserRole
                {
                    User = user,
                    RoleId = role.Id,
                    AssignedAt = DateTime.UtcNow
                });
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var roleCodes = existingRoles.Select(r => r.Code).ToList();

            return new UserResponseDto(
                user.Id,
                user.PersonId,
                user.Username,
                user.Enabled,
                roleCodes,
                user.CreatedAt
            );
        }

        public async Task<AuthResponseDto> AuthenticateAsync(LoginRequestDto request)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null || !user.Enabled)
                throw new Exception("Credenciales inválidas o usuario deshabilitado.");

            bool isValid = _passwordHasher.VerifyPassword(request.Password, user.PasswordHash);
            if (!isValid)
                throw new Exception("Credenciales inválidas.");

            user.LastLogin = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Obtener la lista de códigos de roles (ej: ["ADMIN", "MAGISTRATE"])
            var roles = user.UserRoles
                .Where(ur => ur.Role.Enabled)
                .Select(ur => ur.Role.Code)
                .ToList();
            
            var (token, expiration) = _jwtGenerator.GenerateToken(user, roles);
            return new AuthResponseDto(token, user.Username, roles, expiration);
        }

    }
}