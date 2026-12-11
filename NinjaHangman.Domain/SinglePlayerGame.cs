namespace NinjaHangman.Domain;

public sealed class SinglePlayerGame
{
	private static readonly TimeSpan RoundDuration = TimeSpan.FromMinutes(3);
	private readonly Round _round;
	private readonly TimeProvider _timeProvider;
	private readonly long _startedTimestamp;

	public SinglePlayerGame(string secretWord, IWordProfanityValidator profanityValidator, TimeProvider? timeProvider = null)
	{
		ArgumentNullException.ThrowIfNull(profanityValidator);
		_timeProvider = timeProvider ?? TimeProvider.System;
		_round = new Round(secretWord, profanityValidator, 1, useClassicPattern: true);
		_startedTimestamp = _timeProvider.GetTimestamp();
	}

	public RoundState State => _round.State;

	public string CurrentPattern => _round.IsCompleted ? CompletedWord! : _round.DisplayPattern;

	public IReadOnlyCollection<string> AttemptedLetters => _round.AttemptedLetters;

	public int RemainingErrors => _round.RemainingErrors;

	public TimeSpan TimeRemaining => _round.IsCompleted
		? TimeSpan.Zero
		: Max(TimeSpan.Zero, RoundDuration - _timeProvider.GetElapsedTime(_startedTimestamp));

	public string? CompletedWord => _round.IsCompleted ? _round.SecretWord.OriginalWord : null;

	public GuessResult Guess(string letter)
	{
		if (TryExpire())
		{
			return new GuessResult(GuessOutcome.RoundTimedOut, false, true, RemainingErrors, letter, "Round time has expired.");
		}

		return _round.Guess(letter);
	}

	public bool TryExpire()
	{
		if (_round.State != RoundState.InProgress || TimeRemaining > TimeSpan.Zero)
		{
			return false;
		}

		_round.Expire();
		return true;
	}

	private static TimeSpan Max(TimeSpan left, TimeSpan right) => left > right ? left : right;
}
