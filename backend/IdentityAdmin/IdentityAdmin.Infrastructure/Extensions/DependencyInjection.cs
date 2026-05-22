using FluentValidation;
using IdentityAdmin.Infrastructure.Contexts;
using IdentityAdmin.Infrastructure.Services.Email;
using IdentityAdmin.SharedKernel.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenIddict.Abstractions;
using System.Reflection;

namespace IdentityAdmin.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Registers infrastructure services such as IEmailService.
        /// </summary>
        /// <param name="services">The IServiceCollection to add services to.</param>
        /// <returns>The IServiceCollection for chaining.</returns>
        public static IServiceCollection AddIdentityAdminInfrastructure(
            this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<IdentityAdminDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions => sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null
                    )
                )
            );

            services.AddScoped<IIdentityAdminDbContext, IdentityAdminDbContext>();

            services.AddOpenIddict()
                .AddCore(options =>
                {
                    options.UseEntityFrameworkCore()
                        .UseDbContext<IdentityAdminDbContext>();
                });

            services.AddScoped<IEmailService, EmailService>();

            services.Configure<MailerSendSettings>(options =>
                configuration.GetSection("MailerSend").Bind(options));

            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            return services;
        }
    }
}
