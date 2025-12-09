namespace Place_App.Core.Domain;

public class Favorite
{
    public int FavoriteId { get; set; }
    public int UserId { get; set; }
    public int WorkspaceId { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Workspace Workspace { get; set; } = null!;
}

