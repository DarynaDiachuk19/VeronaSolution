using Application.Common.Interfaces.Repositories;
using Infrastructure.Persistence.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Application.Common.Interfaces.Queries;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public static class ConfigurePersistenceService
    {
        public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            var dataSourceBuilder = new NpgsqlDataSourceBuilder(configuration.GetConnectionString("DefaultConnection"));
            dataSourceBuilder.EnableDynamicJson();
            var dataSource = dataSourceBuilder.Build();

            services.AddDbContext<ApplicationDbContext>(
                options => options.UseNpgsql(
                    dataSource,
                    builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
                .UseSnakeCaseNamingConvention()
                .ConfigureWarnings(w => w.Ignore(CoreEventId.ManyServiceProvidersCreatedWarning)));

            services.AddScoped<ApplicationDbContextInitialiser>();
            services.AddRepositories();
        }

        public static void AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<BookingRepository>();
            services.AddScoped<IBookingRepository>(provider => provider.GetRequiredService<BookingRepository>());
            services.AddScoped<IBookingQueries>(provider => provider.GetRequiredService<BookingRepository>());

            services.AddScoped<CustomerRepository>();
            services.AddScoped<ICustomerRepository>(provider => provider.GetRequiredService<CustomerRepository>());
            services.AddScoped<ICustomerQueries>(provider => provider.GetRequiredService<CustomerRepository>());

            services.AddScoped<OptionRepository>();
            services.AddScoped<IOptionRepository>(provider => provider.GetRequiredService<OptionRepository>());
            services.AddScoped<IOptionQueries>(provider => provider.GetRequiredService<OptionRepository>());

            services.AddScoped<RoomRepository>();
            services.AddScoped<IRoomRepository>(provider => provider.GetRequiredService<RoomRepository>());
            services.AddScoped<IRoomQueries>(provider => provider.GetRequiredService<RoomRepository>());

            services.AddScoped<BookingOptionRepository>();
            services.AddScoped<IBookingOptionRepository>(provider => provider.GetRequiredService<BookingOptionRepository>());


        }
    }
}

//docker run --name verona-postgres -p 5432:5432 -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=4321 -e POSTGRES_DB=verona-db -d postgres
//Add-Migration ManyToMany -Project Infrastructure -StartupProject API -OutputDir Persistence/Migrations