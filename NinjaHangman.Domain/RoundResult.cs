namespace NinjaHangman.Domain;

public enum RoundOutcome
{
	Won,
	Lost
}

public enum RoundEndReason
{
	GuessedWord,
	ErrorsExhausted,
	TimedOut
}

public sealed record RoundResult(
	int RoundNumber,
	RoundOutcome Outcome,
	string SecretWordOriginal,
	string SecretWordNormalized,
	int ErrorCount,
	bool Completed)
{
	public bool IsCompleted => Completed;

	public MatchPlayer? Setter { get; init; }

	public MatchPlayer? Guesser { get; init; }

	public MatchPlayer? Winner { get; init; }

	public bool IsTieBreak { get; init; }

	public RoundEndReason CompletionReason { get; init; }
}
