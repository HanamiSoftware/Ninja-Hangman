namespace NinjaHangman.Domain;

public sealed class GameSession
{
	private const int OrdinaryRoundCount = 4;
	private static readonly TimeSpan RoundDuration = TimeSpan.FromMinutes(3);
	private readonly IWordProfanityValidator _profanityValidator;
	private readonly TimeProvider _timeProvider;
	private readonly List<RoundResult> _completedRounds = new();
	private readonly HashSet<MatchPlayer> _tieBreakRequests = new();
	private readonly MatchPlayer _firstSetter;
	private bool _currentRoundIsTieBreak;
	private long? _currentRoundStartedTimestamp;

	public GameSession()
		: this(new FileWordProfanityValidator(), MatchPlayer.PlayerOne, TimeProvider.System)
	{
	}

	public GameSession(IWordProfanityValidator profanityValidator)
		: this(profanityValidator, MatchPlayer.PlayerOne, TimeProvider.System)
	{
	}

	public GameSession(IWordProfanityValidator profanityValidator, MatchPlayer firstSetter)
		: this(profanityValidator, firstSetter, TimeProvider.System)
	{
	}

	public GameSession(IWordProfanityValidator profanityValidator, MatchPlayer firstSetter, TimeProvider timeProvider)
	{
		_profanityValidator = profanityValidator ?? throw new ArgumentNullException(nameof(profanityValidator));
		_timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
		if (!Enum.IsDefined(firstSetter))
		{
			throw new ArgumentOutOfRangeException(nameof(firstSetter));
		}

		_firstSetter = firstSetter;
		MatchState = MatchState.NotStarted;
	}

	public MatchState MatchState { get; private set; }

	public Round? CurrentRound { get; private set; }

	public MatchPlayer? CurrentSetter { get; private set; }

	public MatchPlayer? CurrentGuesser { get; private set; }

	public IReadOnlyList<RoundResult> RoundResults => _completedRounds.AsReadOnly();

	public IReadOnlyList<RoundResult> OrdinaryRoundResults => _completedRounds
		.Where(result => !result.IsTieBreak)
		.ToList()
		.AsReadOnly();

	public RoundResult? TieBreakResult => _completedRounds.SingleOrDefault(result => result.IsTieBreak);

	public IReadOnlySet<MatchPlayer> TieBreakRequests => _tieBreakRequests.ToHashSet();

	public MatchPlayer? TieBreakProposer { get; private set; }

	public bool IsTieBreakRequired { get; private set; }

	public int PlayerOneScore => ScoreFor(MatchPlayer.PlayerOne);

	public int PlayerTwoScore => ScoreFor(MatchPlayer.PlayerTwo);

	public MatchPlayer? MatchWinner { get; private set; }

	public MatchPlayer? MatchForfeitingPlayer { get; private set; }

	public MatchEndReason? MatchCompletionReason { get; private set; }

	public TimeSpan? CurrentRoundTimeRemaining => _currentRoundStartedTimestamp is long startedAt
		&& CurrentRound?.State == RoundState.InProgress
		? Max(TimeSpan.Zero, RoundDuration - _timeProvider.GetElapsedTime(startedAt))
		: null;

	public Round StartRound(string secretWord)
	{
		if (MatchState is not (MatchState.NotStarted or MatchState.InProgress))
		{
			throw new InvalidOperationException("Ordinary rounds cannot be started in the current match state.");
		}

		if (CurrentRound is not null)
		{
			throw new InvalidOperationException("The current round must be completed before starting another round.");
		}

		var ordinaryRoundsPlayed = _completedRounds.Count(result => !result.IsTieBreak);
		if (ordinaryRoundsPlayed >= OrdinaryRoundCount)
		{
			throw new InvalidOperationException("All ordinary rounds have been completed.");
		}

		var setter = ordinaryRoundsPlayed % 2 == 0 ? _firstSetter : OtherPlayer(_firstSetter);
		CurrentRound = CreateRound(secretWord, ordinaryRoundsPlayed + 1);
		CurrentSetter = setter;
		CurrentGuesser = OtherPlayer(setter);
		_currentRoundIsTieBreak = false;
		MatchState = MatchState.InProgress;
		StartRoundTimer();
		return CurrentRound;
	}

	public bool RequestTieBreak(MatchPlayer requester)
	{
		if (!Enum.IsDefined(requester))
		{
			throw new ArgumentOutOfRangeException(nameof(requester));
		}

		if (MatchState is not (MatchState.TieBreakPending or MatchState.TieBreakInProgress))
		{
			throw new InvalidOperationException("A tie-break request is only allowed after a 2-2 result.");
		}

		if (!_tieBreakRequests.Add(requester))
		{
			return false;
		}

		TieBreakProposer ??= requester;
		return true;
	}

	public Round StartTieBreakRound(string secretWord)
	{
		if (MatchState != MatchState.TieBreakPending)
		{
			throw new InvalidOperationException("A tie-break is not pending.");
		}

		if (TieBreakProposer is null)
		{
			throw new InvalidOperationException("A player must request the tie-break before its round can start.");
		}

		CurrentRound = CreateRound(secretWord, OrdinaryRoundCount + 1);
		CurrentSetter = TieBreakProposer;
		CurrentGuesser = OtherPlayer(TieBreakProposer.Value);
		_currentRoundIsTieBreak = true;
		MatchState = MatchState.TieBreakInProgress;
		StartRoundTimer();
		return CurrentRound;
	}

	public GuessResult Guess(string letter)
	{
		if (CurrentRound is null)
		{
			return new GuessResult(GuessOutcome.RoundNotStarted, false, false, 0, letter, "No round is active.");
		}

		var remainingErrors = CurrentRound.RemainingErrors;
		if (TryExpireCurrentRound())
		{
			return new GuessResult(GuessOutcome.RoundTimedOut, false, true, remainingErrors, letter, "Round time has expired.");
		}

		var result = CurrentRound.Guess(letter);
		if (result.RoundCompleted)
		{
			CompleteCurrentRound();
		}

		return result;
	}

	public bool TryExpireCurrentRound()
	{
		if (CurrentRound is null || CurrentRound.State != RoundState.InProgress)
		{
			return false;
		}

		if (_currentRoundStartedTimestamp is not long startedAt
			|| _timeProvider.GetElapsedTime(startedAt) < RoundDuration)
		{
			return false;
		}

		CurrentRound.Expire();
		CompleteCurrentRound();
		return true;
	}

	public void Resign(MatchPlayer player) => EndMatchByForfeit(player, MatchEndReason.Resignation);

	public void Abandon(MatchPlayer player) => EndMatchByForfeit(player, MatchEndReason.Abandonment);

	private RoundResult CompleteCurrentRound()
	{
		if (CurrentRound is null)
		{
			throw new InvalidOperationException("No round is active.");
		}

		if (CurrentRound.State is not (RoundState.Won or RoundState.Lost))
		{
			throw new InvalidOperationException("The current round has not reached a valid result.");
		}

		var rawResult = CurrentRound.FinishRound();
		var winner = rawResult.Outcome == RoundOutcome.Won ? CurrentGuesser : CurrentSetter;
		var result = rawResult with
		{
			Setter = CurrentSetter,
			Guesser = CurrentGuesser,
			Winner = winner,
			IsTieBreak = _currentRoundIsTieBreak
		};
		_completedRounds.Add(result);
		CurrentRound = null;
		CurrentSetter = null;
		CurrentGuesser = null;
		_currentRoundStartedTimestamp = null;

		if (result.IsTieBreak)
		{
			MatchWinner = winner;
			MatchState = MatchState.Completed;
			MatchCompletionReason = global::NinjaHangman.Domain.MatchEndReason.TieBreak;
		}
		else
		{
			var ordinaryRoundsPlayed = _completedRounds.Count(completed => !completed.IsTieBreak);
			if (ordinaryRoundsPlayed == OrdinaryRoundCount)
			{
				IsTieBreakRequired = PlayerOneScore == 2 && PlayerTwoScore == 2;
				if (IsTieBreakRequired)
				{
					MatchState = MatchState.TieBreakPending;
				}
				else
				{
					MatchWinner = PlayerOneScore > PlayerTwoScore ? MatchPlayer.PlayerOne : MatchPlayer.PlayerTwo;
					MatchState = MatchState.Completed;
					MatchCompletionReason = global::NinjaHangman.Domain.MatchEndReason.OrdinaryRounds;
				}
			}
			else
			{
				MatchState = MatchState.InProgress;
			}
		}

		return result;
	}

	private void EndMatchByForfeit(MatchPlayer player, MatchEndReason reason)
	{
		if (!Enum.IsDefined(player))
		{
			throw new ArgumentOutOfRangeException(nameof(player));
		}

		if (MatchState is MatchState.NotStarted or MatchState.Completed)
		{
			throw new InvalidOperationException("A forfeit is only allowed during an active match.");
		}

		CurrentRound?.Abort();
		CurrentRound = null;
		CurrentSetter = null;
		CurrentGuesser = null;
		_currentRoundStartedTimestamp = null;
		MatchForfeitingPlayer = player;
		MatchWinner = OtherPlayer(player);
		MatchCompletionReason = reason;
		MatchState = MatchState.Completed;
	}

	private void StartRoundTimer() => _currentRoundStartedTimestamp = _timeProvider.GetTimestamp();

	private static TimeSpan Max(TimeSpan left, TimeSpan right) => left >= right ? left : right;

	private Round CreateRound(string secretWord, int roundNumber)
	{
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

		return new Round(secretWord, _profanityValidator, roundNumber);
	}

	private int ScoreFor(MatchPlayer player) => _completedRounds.Count(
		result => !result.IsTieBreak && result.Winner == player);

	private static MatchPlayer OtherPlayer(MatchPlayer player) =>
		player == MatchPlayer.PlayerOne ? MatchPlayer.PlayerTwo : MatchPlayer.PlayerOne;
}
