namespace LivePoll.Api.Models;

public class Poll
{
    public int Id { get; set; }
    public string Question { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<PollOption> Options { get; set; } = new();
}
