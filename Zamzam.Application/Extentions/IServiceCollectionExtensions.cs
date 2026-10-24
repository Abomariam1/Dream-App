using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Zamzam.Application.Features.V1.Builders;

namespace Zamzam.Application.Extentions;

public static class IServiceCollectionExtensions
{
    public static void AddApplicationLayer(this IServiceCollection services)
    {
        services.AddAutomapper();
        services.AddMediator();
        services.AddValidators();
        //services.AddIdentity();
        services.AddTransient<SalesOrderBuilder>();
        //services.AddSingleton<SalesOrderOptions>();
    }
    private static void AddAutomapper(this IServiceCollection services) =>
        services.AddAutoMapper(_ => { }, Assembly.GetExecutingAssembly());

    private static void AddMediator(this IServiceCollection services) =>
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

    private static void AddValidators(this IServiceCollection services) =>
        services.AddValidation();
}
