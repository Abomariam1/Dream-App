using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Zamzam.Application.Interfaces;
using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Common.Interfaces;
using Zamzam.Infrastructure.ExeptionHandler;
using Zamzam.Infrastructure.Services;

namespace Zamzam.Infrastructure.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static void AddInfrastructureLayer(this IServiceCollection services)
        {
            services.AddServices();
        }
        private static void AddServices(this IServiceCollection services)
        {
            services
                .AddTransient<IMediator, Mediator>()
                .AddTransient<IDomainEventDispatcher, DomainEventDispatcher>()
                .AddTransient<IDateTimeService, DateTimeService>()
                .AddTransient<IEmailService, EmailService>()
                .AddExceptionHandler<GlobalExceptionHandler>()
                .AddProblemDetails();
        }
    }
}
