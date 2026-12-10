namespace NinjaHangman.Domain;

public sealed class Round
{
	private const int MaxErrorsPerRound = 6;
	private readonly HashSet<char> _revealedLetters = new();

	public Round(string secretWord, IWordProfanityValidator? profanityValidator = null, int roundNumber = 1)
	{
		if (string.IsNullOrWhiteSpace(secretWord))
		{
			throw new ArgumentException("Secret word is required.", nameof(secretWord));
		}

		var formalValidation = WordValidator.Validate(secretWord);
		if (!formalValidation.IsValid)
		{
			throw new ArgumentException(formalValidation.ErrorMessage ?? "Invalid word.", nameof(secretWord));
		}

		if (profanityValidator is null)
		{
			throw new InvalidOperationException("A profanity validator must be provided before a real round can start.");
		}

		var profanityValidation = profanityValidator.ValidateProfanity(secretWord);
		if (!profanityValidation.IsValid)
		{
			throw new ArgumentException(profanityValidation.ErrorMessage ?? "Word is not allowed.", nameof(secretWord));
		}

		SecretWord = new SecretWord(secretWord);
		AttemptedLetters = new AttemptedLetters();
		RemainingErrors = MaxErrorsPerRound;
		State = RoundState.InProgress;
		RoundNumber = roundNumber;
	}

	public SecretWord SecretWord { get; }

	public AttemptedLetters AttemptedLetters { get; }

	public int RemainingErrors { get; private set; }

	public RoundState State { get; private set; }

	public IReadOnlyCollection<char> RevealedLetters => _revealedLetters.ToList().AsReadOnly();

	public bool IsCompleted => State == RoundState.Won || State == RoundState.Lost || State == RoundState.Completed;

	public int RoundNumber { get; private set; }

	public GuessResult Guess(string letter)
	{
		if (State == RoundState.Won || State == RoundState.Lost || State == RoundState.Completed)
		{
			return new GuessResult(GuessOutcome.RoundAlreadyCompleted, false, true, RemainingErrors, letter, "Round is already completed.");
		}

		if (string.IsNullOrWhiteSpace(letter) || letter.Length != 1)
		{
			return new GuessResult(GuessOutcome.InvalidInput, false, false, RemainingErrors, letter, "A single letter is required.");
		}

		var normalizedLetter = WordValidator.NormalizeForComparison(letter);
		if (string.IsNullOrEmpty(normalizedLetter))
		{
			return new GuessResult(GuessOutcome.InvalidInput, false, false, RemainingErrors, letter, "Only alphabetic letters are allowed.");
		}

		if (AttemptedLetters.Contains(normalizedLetter))
		{
			return new GuessResult(GuessOutcome.RepeatedAttempt, false, false, RemainingErrors, normalizedLetter, "Letter was already attempted.");
		}

		AttemptedLetters.TryAdd(normalizedLetter);

		if (SecretWord.ContainsLetter(normalizedLetter))
		{
			_revealedLetters.Add(normalizedLetter[0]);

			if (IsWordSolved())
			{
				State = RoundState.Won;
				return new GuessResult(GuessOutcome.Correct, true, true, RemainingErrors, normalizedLetter, null);
			}

			return new GuessResult(GuessOutcome.Correct, true, false, RemainingErrors, normalizedLetter, null);
		}

		RemainingErrors--;
		if (RemainingErrors <= 0)
		{
			State = RoundState.Lost;
			return new GuessResult(GuessOutcome.Incorrect, false, true, RemainingErrors, normalizedLetter, null);
		}

		return new GuessResult(GuessOutcome.Incorrect, false, false, RemainingErrors, normalizedLetter, null);
	}

	public RoundResult FinishRound()
	{
		if (State == RoundState.InProgress)
		{
			State = RoundState.Completed;
		}

		var outcome = State == RoundState.Won ? RoundOutcome.Won : RoundOutcome.Lost;
		return new RoundResult(
			RoundNumber,
			outcome,
			SecretWord.OriginalWord,
			SecretWord.NormalizedWord,
			MaxErrorsPerRound - RemainingErrors,
			true);
	}

	private bool IsWordSolved()
	{
		var normalizedWord = SecretWord.NormalizedWord;
		var revealedSet = new HashSet<char>(_revealedLetters);
		var secretLetters = normalizedWord.Distinct().ToHashSet();
		return secretLetters.SetEquals(revealedSet);
	}
}
