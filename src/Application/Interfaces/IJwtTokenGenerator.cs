using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IJwtTokenGenerator
    {
        (string Token, DateTime Expiration) GenerateToken(User user, IEnumerable<string> roles);
    }
}