using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Dream.Application.Interfaces;
using Dream.Domain.V1.Common;
using Dream.Domain.V1.Common.Interfaces;
using Dream.Infrastructure.ExeptionHandler;
using Dream.Infrastructure.Services;

namespace Dream.Infrastructure.Extensions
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
