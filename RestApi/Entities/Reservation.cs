namespace RestApi.Entities;

public class Reservation
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int RoomId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Room Room { get; set; } = null!;
}
