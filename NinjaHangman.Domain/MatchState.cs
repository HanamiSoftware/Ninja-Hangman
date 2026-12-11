namespace NinjaHangman.Domain;

public enum MatchState
{
	NotStarted,
	InProgress,
	TieBreakPending,
	TieBreakInProgress,
	Completed
}
