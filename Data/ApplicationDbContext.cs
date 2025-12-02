using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ticket_land.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ticket_land.Models.Event> Events { get; set; }
        public DbSet<ticket_land.Models.Reservation> Reservations { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configurar relación Event -> CreatedBy (User)
            builder.Entity<ticket_land.Models.Event>()
                .HasOne(e => e.CreatedBy)
                .WithMany()
                .HasForeignKey(e => e.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            // Configurar relación Reservation -> Event
            builder.Entity<ticket_land.Models.Reservation>()
                .HasOne(r => r.Event)
                .WithMany(e => e.Reservations)
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configurar relación Reservation -> User
            builder.Entity<ticket_land.Models.Reservation>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configurar precisión decimal para precios
            builder.Entity<ticket_land.Models.Event>()
                .Property(e => e.Price)
                .HasPrecision(18, 2);

            builder.Entity<ticket_land.Models.Reservation>()
                .Property(r => r.TotalPrice)
                .HasPrecision(18, 2);

            // Índices para mejorar rendimiento
            builder.Entity<ticket_land.Models.Event>()
                .HasIndex(e => e.Date);

            builder.Entity<ticket_land.Models.Event>()
                .HasIndex(e => e.Category);

            // Configurar tipos de columna para fechas (PostgreSQL timestamp with time zone)
            builder.Entity<ticket_land.Models.Event>()
                .Property(e => e.Date)
                .HasColumnType("timestamp with time zone");

            builder.Entity<ticket_land.Models.Event>()
                .Property(e => e.CreatedAt)
                .HasColumnType("timestamp with time zone");

            builder.Entity<ticket_land.Models.Reservation>()
                .Property(r => r.ReservationDate)
                .HasColumnType("timestamp with time zone");
        }
    }
}
