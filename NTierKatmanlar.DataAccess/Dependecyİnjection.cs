using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NTierKatmanlar.DataAccess.Context;
using NTierKatmanlar.Entities.Model;

namespace NTierKatmanlar.DataAccess
{
    public static class Dependecyİnjection
    {
        public static IServiceCollection AddDataAccess(
            this IServiceCollection services, IConfiguration configuration)
        {
            string? connectionString = configuration.GetConnectionString("SqlServer");
            
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("SqlServer connection string bulunamadı!");
            }

            services.AddDbContext<ApplicationDbContext>(opt =>
            {
                opt.UseSqlServer(connectionString);
            });

            services.AddIdentity<AppUser, AppRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            return services;
        }
    }
}
