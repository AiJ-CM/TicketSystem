using FluentValidation;
using TicketSystem.Application.Common.Behaviors;

namespace TicketSystem.Api.Extensions.ServiceRegistration;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(
            typeof(ValidationBehavior<,>).Assembly);

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(
                typeof(ValidationBehavior<,>).Assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        return services;
    }
}
