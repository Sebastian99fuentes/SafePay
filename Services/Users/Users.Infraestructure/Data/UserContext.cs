
using Microsoft.EntityFrameworkCore;
using Users.Core.Common;
using Users.Core.Entities;
/// <summary>
/// Contexto de base de datos para la entidad <see cref="User"/>,
/// encargado de manejar la conexión y operaciones CRUD con la tabla "Users".
/// </summary>
/// 
namespace Users.Infraestructure.Data
{
    public class UserContext : DbContext 
    {
        private readonly DbContext _dbContext;
        public UserContext(DbContextOptions<UserContext> options) : base(options)
        {
            _dbContext = this;
        }
        
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");

                // Longitudes máximas
                entity.Property(u => u.Nombre)
                      .HasMaxLength(50);

                entity.Property(u => u.Apellido)
                      .HasMaxLength(50);

                entity.Property(u => u.Cedula)
                      .HasMaxLength(20);

                entity.Property(u => u.Email)
                      .HasMaxLength(30);

                entity.Property(u => u.Telefono)
                      .HasMaxLength(15);

                entity.Property(u => u.Provincia)
                      .HasMaxLength(30);

                // Índice único por ejemplo en Email
                entity.HasIndex(u => u.Email)
                      .IsUnique();

                // Si quieres que Cedula también sea única
                entity.HasIndex(u => u.Cedula)
                      .IsUnique();
            });
        }


        public override Task<int> SaveChangesAsync( bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default) 
        {
            foreach(var entry in ChangeTracker.Entries<EntityBase>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = DateTime.UtcNow;
                        entry.Entity.CreatedBy = "sebas"; ///TODO: REPLACE WITH AUTH SERVER
                        break;
                    case EntityState.Modified:
                        entry.Entity.LastModifiedAt = DateTime.UtcNow;
                        entry.Entity.LastModifiedBy = "sebas"; ///TODO: REPLACE WITH AUTH SERVER
                        break;
                }
            }

            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }


    }
}
