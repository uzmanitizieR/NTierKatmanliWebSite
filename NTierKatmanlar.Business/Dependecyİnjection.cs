using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace NTierKatmanlar.Business
{
    public static class Dependecyİnjection
    {
        public static IServiceCollection AddBusiness(
            this IServiceCollection services)
        {
            services.AddMediatR(cfr => cfr.RegisterServicesFromAssembly(typeof(Dependecyİnjection).Assembly));

            services.AddValidatorsFromAssembly(typeof(Dependecyİnjection).Assembly);

            return services;
        }
    }
}
