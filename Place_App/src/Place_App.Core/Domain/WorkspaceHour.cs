namespace Place_App.Core.Domain;

public class WorkspaceHour
{
    public int HourId { get; set; }
    public int WorkspaceId { get; set; }
    public int DayOfWeek { get; set; } // 0=Sunday, 1=Monday, ..., 6=Saturday
    public TimeSpan OpenTime { get; set; }
    public TimeSpan CloseTime { get; set; }

    // Navigation properties
    public Workspace Workspace { get; set; } = null!;
}

