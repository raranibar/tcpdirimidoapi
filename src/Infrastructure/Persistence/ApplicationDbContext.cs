using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext, IAppDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Person> People => Set<Person>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Mapeo Enum nativo de PostgreSQL
            modelBuilder.HasPostgresEnum<GenderType>("gender_type");

            modelBuilder.Entity<Person>(entity =>
            {
                entity.ToTable("people");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Id).HasColumnName("id");
                entity.Property(p => p.FirstName).HasColumnName("first_name").HasMaxLength(100).IsRequired();
                entity.Property(p => p.LastName).HasColumnName("last_name").HasMaxLength(100).IsRequired();
                entity.Property(p => p.SecondLastName).HasColumnName("second_last_name").HasMaxLength(100);
                entity.Property(p => p.Gender).HasColumnName("gender").IsRequired();
                entity.Property(p => p.Email).HasColumnName("email");
                entity.Property(p => p.CreatedAt).HasColumnName("created_at");
                entity.Property(p => p.UpdatedAt).HasColumnName("updated_at");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Id).HasColumnName("id");
                entity.Property(u => u.PersonId).HasColumnName("person_id").IsRequired();
                entity.Property(u => u.Username).HasColumnName("username").IsRequired();
                entity.Property(u => u.PasswordHash).HasColumnName("password_hash").HasMaxLength(255).IsRequired();
                entity.Property(u => u.Enabled).HasColumnName("enabled");
                entity.Property(u => u.FailedAttempts).HasColumnName("failed_attempts");
                entity.Property(u => u.LastLogin).HasColumnName("last_login");
                entity.Property(u => u.LockedUntil).HasColumnName("locked_until");
                entity.Property(u => u.PasswordChangedAt).HasColumnName("password_changed_at");
                entity.Property(u => u.CreatedAt).HasColumnName("created_at");
                entity.Property(u => u.UpdatedAt).HasColumnName("updated_at");

                entity.HasOne(u => u.Person)
                    .WithOne(p => p.User)
                    .HasForeignKey<User>(u => u.PersonId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("roles");
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Id).HasColumnName("id");
                entity.Property(r => r.Name).HasColumnName("name").HasMaxLength(80).IsRequired();
                entity.Property(r => r.Code).HasColumnName("code").HasMaxLength(40).IsRequired();
                entity.Property(r => r.Description).HasColumnName("description");
                entity.Property(r => r.Enabled).HasColumnName("enabled");
                entity.Property(r => r.CreatedAt).HasColumnName("created_at");
                entity.Property(r => r.UpdatedAt).HasColumnName("updated_at");
            });

            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.ToTable("user_roles");
                entity.HasKey(ur => new { ur.UserId, ur.RoleId });
                entity.Property(ur => ur.UserId).HasColumnName("user_id");
                entity.Property(ur => ur.RoleId).HasColumnName("role_id");
                entity.Property(ur => ur.AssignedAt).HasColumnName("assigned_at");

                entity.HasOne(ur => ur.User)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(ur => ur.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ur => ur.Role)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(ur => ur.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        }
    }
}