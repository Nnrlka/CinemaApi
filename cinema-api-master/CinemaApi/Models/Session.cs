namespace CinemaApi.Models;

public class Session
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public DateTime StartTime { get; set; }
    public string Hall { get; set; } = "";

    public int TotalSeats { get; set; } = 10;
}