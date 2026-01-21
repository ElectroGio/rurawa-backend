using System.Text;
using Application.Behaviors;
using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using WebApi.Middleware;

namespace WebApi;

public class Startup(IConfiguration configuration)
{
    private IConfiguration Configuration { get; } = configuration;

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddRouting(options => { options.LowercaseUrls = true; });

        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy => { policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader(); });
        });

        var presentationAssembly = typeof(Presentation.AssemblyReference).Assembly;
        services.AddControllers().AddApplicationPart(presentationAssembly).AddJsonOptions(options => 
            // Enable case-insensitive property matching in JSONs
            options.JsonSerializerOptions.PropertyNameCaseInsensitive  = true);
        services.AddMvc(options => { options.SuppressAsyncSuffixInActionNames = false; });

        var applicationAssembly = typeof(Application.AssemblyReference).Assembly;
        var infrastructureAssembly = typeof(Infrastructure.AssemblyReference).Assembly;
        services.AddMediatR(applicationAssembly, infrastructureAssembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddValidatorsFromAssembly(applicationAssembly);

        services.AddInfrastructure(Configuration);

        // Configure JWT Authentication
        var jwtSettings = Configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["Secret"];
        
        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidateAudience = true,
                    ValidAudience = jwtSettings["Audience"],
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        // Configure Authorization with Permissions
        services.AddAuthorization(options =>
        {
            // Add permission-based policies
            options.AddPolicy("Permission:CanAccessAdminPanel", policy =>
                policy.Requirements.Add(new WebApi.Authorization.PermissionRequirement("CanAccessAdminPanel")));
            
            options.AddPolicy("Permission:CanManageUsers", policy =>
                policy.Requirements.Add(new WebApi.Authorization.PermissionRequirement("CanManageUsers")));
        });

        services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler, WebApi.Authorization.PermissionHandler>();

        services.AddSwaggerGen(options =>
        {
            var presentationDocumentationFile = $"{presentationAssembly.GetName().Name}.xml";
            var presentationDocumentationFilePath =
                Path.Combine(AppContext.BaseDirectory, presentationDocumentationFile);
            options.IncludeXmlComments(presentationDocumentationFilePath);

            options.SwaggerDoc("v1", new OpenApiInfo { Title = "Rurawa API", Version = "v1" });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description =
                    "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\""
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new List<string>()
                }
            });
        });

        services.AddTransient<ExceptionHandlingMiddleware>();

        services.AddHealthChecks()
            .AddCheck("System", () => HealthCheckResult.Healthy())
            .AddNpgSql(Configuration.GetConnectionString("SQLConnection")!, name: "Database");
    }


    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();

            app.UseSwagger();

            app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "Web v1"));
        }

        app.UseMiddleware<ExceptionHandlingMiddleware>();

        app.UseHttpsRedirection();

        app.UseCors("AllowAll");

        app.UseRouting();

        app.UseAuthentication();

        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapHealthChecks("/api/health");
        });
    }
}