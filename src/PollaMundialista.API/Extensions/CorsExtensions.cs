namespace PollaMundialista.API.Extensions;

public static class CorsExtensions
{
    public const string AngularPolicyName = "AngularLocalhost";

    public static IServiceCollection AddCorsForAngular(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(AngularPolicyName, policy =>
            {
                policy.WithOrigins("http://localhost:4200")
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });

        return services;
    }
}
