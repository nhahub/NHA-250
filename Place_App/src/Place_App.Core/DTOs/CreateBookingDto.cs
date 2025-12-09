namespace Place_App.Core.DTOs;

public class CreateBookingDto
{
    public int PriceId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int NumberOfPeople { get; set; }
}

