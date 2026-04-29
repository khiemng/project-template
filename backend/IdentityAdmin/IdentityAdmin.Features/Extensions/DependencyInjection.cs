using FluentValidation;
using IdentityAdmin.Features.Users.Services;
using IdentityAdmin.Features.Users.Services.Interfaces;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityAdmin.Features.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddIdentityAdminFeature(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

            services.AddScoped<IUserPermissionService, UserPermissionService>();
            services.AddScoped<IUserAvatarService, UserAvatarService>();

            return services;
        }
    }
}
