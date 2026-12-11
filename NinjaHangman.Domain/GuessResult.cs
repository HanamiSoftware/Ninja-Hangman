namespace NinjaHangman.Domain;

public enum GuessOutcome
{
	Correct,
	Incorrect,
	RepeatedAttempt,
	InvalidInput,
	RoundAlreadyCompleted,
	RoundNotStarted,
	RoundTimedOut
}

public sealed record GuessResult(
	GuessOutcome Outcome,
	bool WasLetterRevealed,
	bool RoundCompleted,
	int ErrorCount,
	string? Letter = null,
	string? ErrorMessage = null)
{
	public bool IsSuccessful => Outcome == GuessOutcome.Correct || Outcome == GuessOutcome.Incorrect;
}
