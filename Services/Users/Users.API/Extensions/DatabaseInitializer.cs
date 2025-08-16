using Microsoft.EntityFrameworkCore;
using Users.Infraestructure.Data;
// database created in memory for testing purposes
namespace Users.API.Extensions
{
    public interface IDatabaseInitializer
    {
        Task InitializeAsync();
    }


    public class DatabaseInitializer : IDatabaseInitializer
    {
        private readonly UserContext _context;
        private readonly ILogger<UserContextSeed> _logger;
        public DatabaseInitializer(UserContext context, ILogger<UserContextSeed> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        public async Task InitializeAsync()
        {
            try
            {
                await _context.Database.MigrateAsync();
                await UserContextSeed.SeedAsync(_context, _logger);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while initializing the database");
                throw;
            }
        }
    }
}
