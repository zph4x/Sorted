using Microsoft.Extensions.DependencyInjection;
using Sorted.Application.Interfaces;
using Sorted.Application.Services;
using Sorted.Core.Interfaces;
using Sorted.Infrastructure.Persistence;
using Sorted.Infrastructure.Repositories;
using Infrastructure.Services;
using System.IO;

namespace Sorted.UI.WPF.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Core & Infrastructure
            services.AddSingleton<ConfigService>(provider => ConfigService.Instance);
            services.AddSingleton<IDataBase, DataBase>();
            services.AddTransient<IFileRepository, StgFileRepository>();
            
            // Application Services
            services.AddSingleton<ISearchService, SearchService>(); // Singleton to maintain index
            services.AddTransient<IExportService, ExportService>();
            services.AddTransient<ISqlGenerator, SqlGenerator>();

            // ViewModels (to be added later)
            
            // Views (to be added later)

            return services;
        }
    }
}
