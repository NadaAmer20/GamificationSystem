using FluentValidation;
using GamificationSystem.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace GamificationSystem.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            services.AddScoped<IRuleEngineService, RuleEngineService>();

            return services;
        }
    }
}
