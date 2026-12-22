namespace LivePoll.Api.Dtos;

public record CreatePollRequest(string Question, List<string> Options);

public record VoteRequest(int OptionId);

public record OptionResult(int Id, string Text, int Votes);

public record PollResponse(int Id, string Question, int TotalVotes, List<OptionResult> Options);
