namespace NinjaHangman.Domain;

public sealed class GameSession
{
	private readonly IWordProfanityValidator _profanityValidator;
	private readonly List<RoundResult> _completedRounds = new();

	public GameSession()
		: this(new FileWordProfanityValidator())
	{
	}

	public GameSession(IWordProfanityValidator profanityValidator)
	{
		_profanityValidator = profanityValidator ?? throw new ArgumentNullException(nameof(profanityValidator));
		MatchState = MatchState.NotStarted;
	}

	public MatchState MatchState { get; private set; }

	public Round? CurrentRound { get; private set; }

	public IReadOnlyList<RoundResult> RoundResults => _completedRounds.AsReadOnly();

	public Round StartRound(string secretWord)
	{
		if (MatchState == MatchState.Completed)
		{
			throw new InvalidOperationException("This match is already completed.");
		}

		if (CurrentRound is { State: RoundState.InProgress })
		{
			throw new InvalidOperationException("A round is already in progress.");
		}

		var validation = WordValidator.Validate(secretWord);
		if (!validation.IsValid)
		{
			throw new InvalidOperationException(validation.ErrorMessage ?? "Secret word is invalid.");
		}

		var profanityValidation = _profanityValidator.ValidateProfanity(secretWord);
		if (!profanityValidation.IsValid)
		{
			throw new InvalidOperationException(profanityValidation.ErrorMessage ?? "Word is not allowed.");
		}

		var nextRoundNumber = _completedRounds.Count + 1;
		CurrentRound = new Round(secretWord, _profanityValidator, nextRoundNumber);
		MatchState = MatchState.InProgress;
		return CurrentRound;
	}

	public RoundResult CompleteCurrentRound()
	{
		if (CurrentRound is null)
		{
			throw new InvalidOperationException("No round is active.");
		}

		if (CurrentRound.State == RoundState.InProgress)
		{
			throw new InvalidOperationException("The current round is still in progress.");
		}

		var result = CurrentRound.FinishRound();
		_completedRounds.Add(result);

		if (_completedRounds.Count >= 2)
		{
			MatchState = MatchState.Completed;
		}
		else
		{
			CurrentRound = null;
			MatchState = MatchState.InProgress;
		}

		return result;
	}
}
