using System.ComponentModel.DataAnnotations;

namespace CinemaApi.DTOs;

public class CreateTicketDto
{
    [Required]
    public int SessionId { get; set; }
    
    [Required]
    public string CustomerName { get; set; }
    
    [Required]
    [Range(1, 100)]
    public int SeatNumber { get; set; }
}