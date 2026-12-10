namespace NinjaHangman.Domain;

public enum RoundOutcome
{
	Won,
	Lost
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
}
