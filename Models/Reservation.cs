using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ticket_land.Models
{
    public enum ReservationStatus
    {
        Pending,
        Confirmed,
        Cancelled
    }

    public class Reservation
    {
        public int Id { get; set; }

        // Relación con el evento
        [Required]
        public int EventId { get; set; }
        public Event? Event { get; set; }

        // Relación con el usuario que hizo la reserva
        [Required]
        public string UserId { get; set; } = string.Empty;
        public IdentityUser? User { get; set; }

        [Required(ErrorMessage = "La fecha de reserva es requerida")]
        public DateTime ReservationDate { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "El número de tickets es requerido")]
        [Range(1, 100, ErrorMessage = "Debe reservar entre 1 y 100 tickets")]
        public int NumberOfTickets { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal TotalPrice { get; set; }

        [Required]
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

        public DateTime? ConfirmedAt { get; set; }
        public DateTime? CancelledAt { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        // Propiedades calculadas
        public bool CanBeCancelled => Status != ReservationStatus.Cancelled && Event != null && Event.Date > DateTime.Today;
        public string StatusDisplay => Status switch
        {
            ReservationStatus.Pending => "Pendiente",
            ReservationStatus.Confirmed => "Confirmada",
            ReservationStatus.Cancelled => "Cancelada",
            _ => "Desconocido"
        };
    }
}
