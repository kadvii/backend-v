using eVisaPlatform.Application.Interfaces;
using eVisaPlatform.Application.Services;
using eVisaPlatform.Domain.Entities;
using eVisaPlatform.Infrastructure.Data;
using eVisaPlatform.Infrastructure.Repositories;
using eVisaPlatform.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace eVisaPlatform.Infrastructure.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly("eVisaPlatform.Infrastructure")));

        // Repositories & UoW
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // JWT Token Service
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        // Password Hasher
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

        // Application Services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IVisaApplicationService, VisaApplicationService>();
        services.AddScoped<IDocumentService, DocumentService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IFamilyVisaService, FamilyVisaService>();
        services.AddScoped<ISupportService, SupportService>();
        services.AddScoped<ITravelConsultantService, TravelConsultantService>();
        services.AddScoped<IVisaAgentService, VisaAgentService>();
        services.AddScoped<IVisaGuaranteeService, VisaGuaranteeService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IReportRepository, ReportRepository>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<ISettingService, SettingService>();

        // JWT Authentication
        var jwtSettings = configuration.GetSection("JwtSettings");
        var key = Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidateAudience = true,
                ValidAudience = jwtSettings["Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        });

        // Authorization Policies
        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
            options.AddPolicy("AdminOrEmployee", policy => policy.RequireRole("Admin", "Employee"));
        });

        return services;
    }
}
