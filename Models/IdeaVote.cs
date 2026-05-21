namespace IdeaBoxApp.Models;

public class IdeaVote
{
    public int Id { get; set; }
    public bool IsAgree { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    //nav to idea
    public int IdeaId { get; set; }
    public Idea? Idea { get; set; }

    //nav to user
    public int UserId { get; set; }
    public User? User { get; set; }
}
