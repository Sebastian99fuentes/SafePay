using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Polly;
using System;

namespace Users.API.Extensions
{
    public static class DbExtensions
    {
        public static IHost MigrateDatabase<TContext>(this IHost host, Action<TContext, IServiceProvider> seeder) where TContext : DbContext
        {
            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                //var logger = services.GetRequiredService<ILogger<TContext>>;
                var context = services.GetService<TContext>();
                try
                {
                    var retry = Policy.Handle<SqlException>()
                         .WaitAndRetry(
                             retryCount: 5,
                             sleepDurationProvider: retryAtemp => TimeSpan.FromSeconds(Math.Pow(2, retryAtemp)),
                             onRetry: (exception, span, cont) =>
                             {
                                 //logger.LogError("Retrying because of {exception} {retry}", exception, span);
                                 
                             });
                    retry.Execute(() => CallSeeder(seeder, context, services));
                }
                catch (SqlException e)
                {
                    //logger.LogError(e, "An error occurred while migrating db: {Name}", typeof(TContext).Name);
                   
                }
            }
            return host;
        }
        private static void CallSeeder<TContext>(Action<TContext, IServiceProvider> seeder, TContext context,
   IServiceProvider services) where TContext : DbContext
        {
            context.Database.Migrate();
            seeder(context, services);
        }
    }
    
}
