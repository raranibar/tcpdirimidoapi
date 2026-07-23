using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public record CreateUserRequestDto(
        long PersonId,
        string Username,
        string Password,
        List<long> RoleIds // Lista de IDs de roles a asignar (ej: [1, 2])
    );

    public record UserResponseDto(
        long Id,
        long PersonId,
        string Username,
        bool Enabled,
        List<string> Roles, // Códigos de roles asignados
        DateTime CreatedAt
    );

    public record LoginRequestDto(
        string Username,
        string Password
    );

    public record AuthResponseDto(
        string Token,
        string Username,
        List<string> Roles, // Retorna los roles en la autenticación
        DateTime Expiration
    );
}