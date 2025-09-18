using System.Reflection;
using Cart.Application.Interfaces;
using Cart.Domain.Strategies;
using Microsoft.Extensions.DependencyInjection;

namespace Cart.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddValidationWithReflection(this IServiceCollection services, Assembly appAssembly)
    {
        foreach (var t in appAssembly.GetTypes()
            .Where(t => typeof(IValidationRule).IsAssignableFrom(t) && t.IsClass && !t.IsAbstract))
            services.AddTransient(typeof(IValidationRule), t);

        services.AddScoped<IGroupRuleStrategyResolver, GroupRuleStrategyResolver>();
        services.AddScoped<IGroupRuleStrategy, EqualThanRule>();
        services.AddScoped<IGroupRuleStrategy, LowerEqualThanRule>();
        return services;
    }
}
