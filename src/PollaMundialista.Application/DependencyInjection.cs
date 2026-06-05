using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PollaMundialista.Application.Common.Behaviors;
using PollaMundialista.Application.Common.Interfaces;
using PollaMundialista.Application.Services;

namespace PollaMundialista.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddScoped<IScoringService, ScoringService>();

        return services;
    }
}
