using System.Data;
using Amazon.CognitoIdentityProvider;
using Application.Abstractions.Providers;
using Application.Abstractions.Services;
using Application.Interfaces;
using Application.Settings;
using Domain.Abstractions;
using Infrastructure.Identity;
using Infrastructure.Messaging.Email;
using Infrastructure.Messaging.Sms;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(builder =>
            builder.UseNpgsql(configuration.GetConnectionString("SQLConnection")));

        services.AddScoped<IDbConnection>(
            factory => factory.GetRequiredService<ApplicationDbContext>().Database.GetDbConnection()
        );

        services.AddScoped<IUnitOfWork>(
            factory => factory.GetRequiredService<ApplicationDbContext>()
        );
        
        // Registers specific repositories as services.
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IActivityRepository,ActivityRepository>();

        var awsOptions = configuration.GetAWSOptions();
        services.AddDefaultAWSOptions(awsOptions);
        services.AddAWSService<IAmazonCognitoIdentityProvider>();

        services.AddScoped<ICognitoService, CognitoService>();
        
        services.Configure<MailSettings>(c => configuration.GetSection("MailSettings").Bind(c));
        services.AddScoped<ISmtpProvider, SmtpProvider>();
        services.AddScoped<IMailService, MailService>();

        services.AddScoped<ISmsProvider, SmsProvider>();
        services.AddScoped<ISmsService, SmsService>();

        return services;
    }
}