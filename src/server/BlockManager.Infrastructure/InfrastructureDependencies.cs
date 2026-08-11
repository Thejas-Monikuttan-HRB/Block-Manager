using BlockManager.Core.Domains;
using BlockManager.Infrastructure.Data;
using BlockManager.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BlockManager.Infrastructure
{
    public static class InfrastructureDependencies
    {
        public static IServiceCollection Register(
            IServiceCollection services,
            IConfiguration configuration)
        {
            // Connection String
            var connectionString =
                configuration.GetConnectionString("DefaultConnection");

            // Database
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(
                    connectionString,
                    sqlOptions =>
                    {
                        sqlOptions.MigrationsAssembly(
                            "BlockManager.Infrastructure");
                    });
            });

            // Identity
            services.AddIdentity<User, IdentityRole>(options =>
            {
                // Password Rules
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;

                // User Rules
                options.User.RequireUniqueEmail = true;

                // Lockout Rules
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(5);

                options.SignIn.RequireConfirmedEmail = false;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            return services;
        }
    }
}