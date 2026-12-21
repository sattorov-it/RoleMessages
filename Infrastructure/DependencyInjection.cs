using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Infrastructure.Authentication;
using Infrastructure.BackgroundJobs;
using Infrastructure.Caching;
using Infrastructure.Data;
using Infrastructure.Email;
using Infrastructure.Identity;
using Infrastructure.Repositories;
using Infrastructure.Storage;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddIdentityCore<AppUser>(options => options.User.RequireUniqueEmail = false)
            .AddEntityFrameworkStores<ApplicationDbContext>();

        services.AddMemoryCache();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<IReplyRepository, ReplyRepository>();
        services.AddScoped<IAttachmentRepository, AttachmentRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IStatisticsRepository, StatisticsRepository>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddSingleton<JwtTokenGenerator>();
        services.AddSingleton<IStatisticsCache, StatisticsCache>();
        services.AddSingleton<FileStorage>();
        services.AddSingleton<IFileStorage>(provider => provider.GetRequiredService<FileStorage>());
        services.AddScoped<IEmailService, MailKitEmailService>();

        services.AddQuartz(quartz =>
        {
            var key = new JobKey("cleanup-files");
            quartz.AddJob<CleanupFilesJob>(job => job.WithIdentity(key));
            quartz.AddTrigger(trigger => trigger.ForJob(key).WithSimpleSchedule(s => s.WithIntervalInHours(24).RepeatForever()));
        });
        services.AddQuartzHostedService();

        return services;
    }
}
