using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ticket_land.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es requerido")]
        [StringLength(200, ErrorMessage = "El título no puede exceder 200 caracteres")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es requerida")]
        [StringLength(2000, ErrorMessage = "La descripción no puede exceder 2000 caracteres")]
        public string Description { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Location { get; set; }

        [Required(ErrorMessage = "La fecha es requerida")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "La hora es requerida")]
        [DataType(DataType.Time)]
        public TimeSpan Time { get; set; }

        [Required(ErrorMessage = "El precio es requerido")]
        [Range(0, 1000000, ErrorMessage = "El precio debe estar entre 0 y 1,000,000")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "La capacidad máxima es requerida")]
        [Range(1, 100000, ErrorMessage = "La capacidad debe estar entre 1 y 100,000")]
        public int MaxCapacity { get; set; }

        public int CurrentReservations { get; set; } = 0;

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Relación con el usuario que creó el evento (Admin)
        [Required]
        public string CreatedById { get; set; } = string.Empty;
        public IdentityUser? CreatedBy { get; set; }

        // Relación con las reservas
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

        // Propiedades calculadas
        public int AvailableCapacity => MaxCapacity - CurrentReservations;
        public bool IsFull => CurrentReservations >= MaxCapacity;
        public bool IsUpcoming => Date >= DateTime.Today;
    }
}
