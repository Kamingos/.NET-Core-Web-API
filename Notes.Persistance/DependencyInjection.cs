using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notes.Application.Interfaces;

namespace Notes.Persistance
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistence(
            this IServiceCollection services,
            // с .NET автоматически инъектится, тут как я понял можно получить доступ
            // ко всем конфигурациям
            IConfiguration configuration) 
        {
            
            var connectionString = configuration["DBConnection"];

            services.AddDbContext<NotesDbContext>(options =>
            {
                options.UseNpgsql();
            });

            services.AddScoped<INotesDbContext>(provider =>
                provider.GetService<NotesDbContext>());

            return services;
        }
    }
}
