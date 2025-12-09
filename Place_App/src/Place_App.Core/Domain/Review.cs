namespace Place_App.Core.Domain;

public class Review
{
    public int ReviewId { get; set; }
    public int WorkspaceId { get; set; }
    public int UserId { get; set; }
    public int Rating { get; set; } // 1-5
    public string? Comment { get; set; }
    public DateTime ReviewDate { get; set; }

    // Navigation properties
    public Workspace Workspace { get; set; } = null!;
    public User User { get; set; } = null!;
}

