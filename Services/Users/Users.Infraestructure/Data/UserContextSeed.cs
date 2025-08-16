using Microsoft.Extensions.Logging;
using Users.Core.Entities;



namespace Users.Infraestructure.Data
{
    public  class UserContextSeed
    {
        public static async Task SeedAsync(UserContext orderContext, ILogger<UserContextSeed> logger)
        {
            {
                try
                {
                    if (!orderContext.Users.Any())
                    {
                        orderContext.Users.AddRange(GetUser());
                        await orderContext.SaveChangesAsync();
                        logger.LogInformation($"Ordering data: {typeof(UserContext).Name} seeded");
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error occurred during database seeding");
                    // Opcional: throw si quieres que falle duro en entornos controlados
                }
            }

        }

        private static User GetUser()
        {
            return new User
            {
                Nombre = "Sebastian",
                Apellido = "Gonzalez",
                Cedula = "1234567890",
                Email = "sssfuentte@gmail.com",
                Telefono = "1234567890",
                Provincia = "Provincia Ejemplo",
                DataNascimento = new DateTime(1990, 1, 1),
                Activo = true
            };


        }
    }
    
}
