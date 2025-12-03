using Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public static class ConfigureIntfrastructureServices
    {
        public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddPersistenceServices(configuration);
           // services.AddEmailSendingService();

        }

       /* public static void AddEmailSendingService(this IServiceCollection services)
        {
            services.AddScoped<IEmailSendingService, EmailSendingService>();
        }*/
    }
}
