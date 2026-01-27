using System.Data;
using Application.Abstractions.Providers;
using Application.Abstractions.Services;
using Application.Interfaces;
using Application.Settings;
using Domain.Abstractions;
using Infrastructure.Identity;
using Infrastructure.Messaging.Email;
using Infrastructure.Messaging.Sms;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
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
        services.AddScoped<IActivityRepository, ActivityRepository>();
        services.AddScoped<IGroupRepository, GroupRepository>();
        services.AddScoped<IWorkZoneRepository, WorkZoneRepository>();
        services.AddScoped<IProjectTeamMemberRepository, ProjectTeamMemberRepository>();
        services.AddScoped<IWorkRouteRepository, WorkRouteRepository>();
        services.AddScoped<IQuestionnaireRepository, QuestionnaireRepository>();

        // Configure Identity
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            // Password settings
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;

            // Lockout settings
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;

            // User settings
            options.User.RequireUniqueEmail = true;
        })
        .AddRoles<ApplicationRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>();

        // JWT Service
        services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
        services.AddScoped<IJwtService, JwtService>();
        
        // SMS Settings and Services
        services.Configure<SmsSettings>(configuration.GetSection("SmsSettings"));
        services.AddScoped<ISmsVerificationService, SmsVerificationService>();
        
        // Mail Settings and Services
        services.Configure<MailSettings>(c => configuration.GetSection("MailSettings").Bind(c));
        services.AddScoped<ISmtpProvider, SmtpProvider>();
        services.AddScoped<IMailService, MailService>();

        services.AddScoped<ISmsProvider, SmsProvider>();
        services.AddScoped<ISmsService, SmsService>();

        return services;
    }
}