using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using RegistrationEmailAPI.Models;
using System.Collections.Generic;

namespace RegistrationEmailAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Loop through all entity types
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                // Loop through each property in the entity
                foreach (var property in entityType.GetProperties())
                {
                    // Apply converter to all DateTime and nullable DateTime fields
                    if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                    {
                        var converter = new ValueConverter<DateTime, DateTime>(
                            v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),  // Convert to UTC when saving
                            v => DateTime.SpecifyKind(v, DateTimeKind.Utc)              // Set Kind to UTC when reading
                        );

                        property.SetValueConverter(converter);
                    }
                }
            }

            base.OnModelCreating(modelBuilder);
        }
    }
}
