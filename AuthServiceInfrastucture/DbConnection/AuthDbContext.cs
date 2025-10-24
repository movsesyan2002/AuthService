using CoreLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AuthServiceInfrastucture.DbConnection;

public class AuthDbContext : DbContext
{
    
    public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
    {}

    public DbSet<UserModel> Users { get; set; } 
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserModel>().
            HasIndex(u => u.UserName).
            IsUnique();

        modelBuilder.Entity<UserModel>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<RefreshToken>()
            .HasOne(r => r.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(r => r.UserId);
    }

    public class AuthDbContextFactory : IDesignTimeDbContextFactory<AuthDbContext>
    {
        public AuthDbContext CreateDbContext(string[] args)
        {
            var optionBuilder = new DbContextOptionsBuilder<AuthDbContext>();
            optionBuilder.UseNpgsql("Host=localhost;Database=Users;Username=postgres;Password=1111");

            return new AuthDbContext(optionBuilder.Options);
        }
    }
}