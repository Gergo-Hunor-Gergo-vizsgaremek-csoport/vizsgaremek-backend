using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VizsgaremekBackend.Models;
using Type = VizsgaremekBackend.Models.Type;

namespace VizsgaremekBackend.Data;

public class VizsgaremekContext(DbContextOptions<VizsgaremekContext> options)
    : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options),
        IDataProtectionKeyContext
{
    public DbSet<Kolcsonzes> Kolcsonzess { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<Log> Logs { get; set; }
    public DbSet<Peldany> Peldanys { get; set; }
    public DbSet<Type> Types { get; set; }
    public override DbSet<User> Users { get; set; }
    public DbSet<Rendeles>  Rendeleses { get; set; }

    public DbSet<DataProtectionKey> DataProtectionKeys { get; set; } = null!;
}