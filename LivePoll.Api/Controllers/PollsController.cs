using LivePoll.Api.Data;
using LivePoll.Api.Dtos;
using LivePoll.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LivePoll.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PollsController : ControllerBase
{
    private readonly AppDbContext _db;

    public PollsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/polls
    [HttpGet]
    public async Task<ActionResult<List<PollResponse>>> GetAll()
    {
        var polls = await _db.Polls
            .Include(p => p.Options)
            .ThenInclude(o => o.Votes)
            .OrderByDescending(p => p.Id)
            .ToListAsync();

        return polls.Select(ToResponse).ToList();
    }

    // GET /api/polls/5
    [HttpGet("{id}")]
    public async Task<ActionResult<PollResponse>> GetById(int id)
    {
        var poll = await FindPoll(id);

        if (poll == null)
        {
            return NotFound();
        }

        return ToResponse(poll);
    }

    // POST /api/polls
    [HttpPost]
    public async Task<ActionResult<PollResponse>> Create(CreatePollRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Question) || request.Options.Count < 2)
        {
            return BadRequest("A poll needs a question and at least 2 options.");
        }

        var poll = new Poll { Question = request.Question.Trim() };

        foreach (var text in request.Options)
        {
            if (!string.IsNullOrWhiteSpace(text))
            {
                poll.Options.Add(new PollOption { Text = text.Trim() });
            }
        }

        _db.Polls.Add(poll);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = poll.Id }, ToResponse(poll));
    }

    // POST /api/polls/5/vote
    [HttpPost("{id}/vote")]
    public async Task<ActionResult<PollResponse>> Vote(int id, VoteRequest request)
    {
        var poll = await FindPoll(id);

        if (poll == null)
        {
            return NotFound();
        }

        var option = poll.Options.FirstOrDefault(o => o.Id == request.OptionId);

        if (option == null)
        {
            return BadRequest("This option does not belong to this poll.");
        }

        option.Votes.Add(new Vote());
        await _db.SaveChangesAsync();

        return ToResponse(poll);
    }

    // Loads one poll with its options and votes.
    private async Task<Poll?> FindPoll(int id)
    {
        return await _db.Polls
            .Include(p => p.Options)
            .ThenInclude(o => o.Votes)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    // Turns a Poll from the database into the JSON we send to the browser.
    private static PollResponse ToResponse(Poll poll)
    {
        var options = poll.Options
            .Select(o => new OptionResult(o.Id, o.Text, o.Votes.Count))
            .ToList();

        var totalVotes = options.Sum(o => o.Votes);

        return new PollResponse(poll.Id, poll.Question, totalVotes, options);
    }
}
