namespace LivePoll.Api.Models;

public class Vote
{
    public int Id { get; set; }
    public int PollOptionId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public PollOption? PollOption { get; set; }
}
