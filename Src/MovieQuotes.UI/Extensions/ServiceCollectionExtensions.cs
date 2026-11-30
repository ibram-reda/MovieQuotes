namespace MovieQuotes.UI.Extensions;

using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MovieQuotes.Application.Features.Movies.Commands;
using MovieQuotes.Infrastructure;
using MovieQuotes.Infrastructure.Data;
using MovieQuotes.Domain.Interfaces;
using MovieQuotes.Infrastructure.Repositories;
using MovieQuotes.UI.Services;
using MovieQuotes.UI.ViewModels;
using System.Linq;
using Avalonia.Controls.Templates;
using MovieQuotes.UI.Views;
using Avalonia.Controls.Notifications;
using MovieQuotes.Application.Features.Movies.Services;
using System.IO;
using System;
using MovieQuotes.Application.Common.Models;
using MovieQuotes.AI;
using MovieQuotes.Application.Features.Movies.Jobs;
using Microsoft.Extensions.Logging;
using Serilog;

public static class ServiceCollectionExtensions
{
    public static void AddCommonServices(
        this IServiceCollection Services,
        Window window,
        SettingsService settingsService)
    {
        Services.AddSingleton(settingsService);
        Services.AddSingleton<IFilesService>(x => new FilesService(window));
        Services.AddSingleton<NavigationService>();
        Services.AddTransient<IDataTemplate, ViewLocator>();
        Services.AddSingleton<INotificationService, NotificationService>();
        Services.AddSingleton<MediaService>();
        Services.AddScoped<WindowNotificationManager>(x => ((MainWindow)window).manger);


        var viewModelsTypes = typeof(ViewModelBase).Assembly.GetTypes()
            .Where(t => t.IsAssignableTo(typeof(ViewModelBase)))
            .Where(t => !t.IsAbstract);
        foreach (var type in viewModelsTypes)
        {
            Services.AddTransient(type);
        }

        Services.AddScoped<IMovieQUnitOfWork, MovieQUnitOfWork>();
        Services.AddScoped<IStudySessionRepository, StudySessionRepository>();

        Services.AddLogging(loggingBuilder =>
            {
                loggingBuilder.ClearProviders();
                loggingBuilder.AddSerilog(dispose: true);
            });
        // add database
        Services.AddDbContext<MovieQuotesDbContext>(
            op => op.UseSqlite(settingsService.Current.ConnectionString),
            ServiceLifetime.Transient);

        var applicationHandlers = typeof(CreateMovieCommand).Assembly.GetTypes()
            .Where(type => type.IsClass && !type.IsAbstract &&
                (type.Name.EndsWith("Handler", StringComparison.Ordinal) ||
                 type.Name.EndsWith("Handlers", StringComparison.Ordinal)));
        foreach (var handler in applicationHandlers)
            Services.AddTransient(handler);

        Services.AddSingleton<AppSettings>(sp =>
        {
            var settingsService = sp.GetRequiredService<SettingsService>();
            return settingsService.Current.ToAppSettings();
        });

        Services.AddSingleton<LLMService>(sp =>
        {
            var appSettings = sp.GetRequiredService<AppSettings>();
            return new LLMService(appSettings.LLMSettings, sp.GetRequiredService<ILogger<LLMService>>());
        });

        Services.AddSingleton<TmdbService>(sp =>
        {
            var appSettings = sp.GetRequiredService<AppSettings>();
            return new TmdbService(appSettings.TmdbApiKey);
        });

        Services.AddSingleton<MovieMetadataJob>(sp =>
        {
            var tmdbService = sp.GetRequiredService<TmdbService>();
            var movieQUnitOfWork = sp.GetRequiredService<IMovieQUnitOfWork>();
            var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<MovieMetadataJob>>();
            return new MovieMetadataJob(movieQUnitOfWork, tmdbService, logger);
        });

    }
}