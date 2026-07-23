using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<Person> People {get;}
        DbSet<User> Users {get;}
        DbSet<Role> Roles { get; }
        DbSet<UserRole> UserRoles { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}