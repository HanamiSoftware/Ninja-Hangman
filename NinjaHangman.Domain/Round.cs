using System.Globalization;

namespace NinjaHangman.Domain;

public sealed class Round
{
	private const int MaxErrorsPerRound = 6;
	private readonly HashSet<char> _revealedLetters = new();
	private readonly HashSet<string> _revealedLetterValues = new(StringComparer.Ordinal);
	private readonly HashSet<int> _initiallyVisiblePositions = new();
	private readonly AttemptedLetters _attemptedLetters;
	private RoundEndReason? _endReason;
	private readonly bool _usesClassicPattern;

	public Round(string secretWord, IWordProfanityValidator? profanityValidator = null, int roundNumber = 1)
		: this(secretWord, profanityValidator, roundNumber, false)
	{
	}

	internal Round(string secretWord, IWordProfanityValidator? profanityValidator, int roundNumber, bool useClassicPattern)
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
		_attemptedLetters = new AttemptedLetters();
		RemainingErrors = MaxErrorsPerRound;
		State = RoundState.InProgress;
		RoundNumber = roundNumber;
		_usesClassicPattern = useClassicPattern;

		if (_usesClassicPattern)
		{
			var textElements = GetTextElements(SecretWord.OriginalWord);
			_initiallyVisiblePositions.Add(0);
			_initiallyVisiblePositions.Add(textElements.Count - 1);
			if (IsWordSolved())
			{
				State = RoundState.Won;
				_endReason = RoundEndReason.GuessedWord;
			}
		}
	}

	internal SecretWord SecretWord { get; }

	public IReadOnlyCollection<string> AttemptedLetters => _attemptedLetters.Values;

	public int RemainingErrors { get; private set; }

	public RoundState State { get; private set; }

	public IReadOnlyCollection<char> RevealedLetters => _revealedLetters.ToList().AsReadOnly();

	internal string DisplayPattern
	{
		get
		{
			var pattern = new System.Text.StringBuilder();
			var textElements = GetTextElements(SecretWord.OriginalWord);
			for (var index = 0; index < textElements.Count; index++)
			{
				var textElement = textElements[index];
				var normalizedLetter = WordValidator.NormalizeLetterForComparison(textElement);
				if (_revealedLetterValues.Contains(normalizedLetter))
				{
					pattern.Append(textElement.ToLowerInvariant());
				}
				else if (_initiallyVisiblePositions.Contains(index))
				{
					pattern.Append(textElement);
				}
				else
				{
					pattern.Append(IsVowel(normalizedLetter) ? '+' : '-');
				}
			}

			return pattern.ToString();
		}
	}

	public bool IsCompleted => State == RoundState.Won || State == RoundState.Lost || State == RoundState.Completed;

	public int RoundNumber { get; private set; }

	internal GuessResult Guess(string letter)
	{
		if (State == RoundState.Won || State == RoundState.Lost || State == RoundState.Completed)
		{
			return new GuessResult(GuessOutcome.RoundAlreadyCompleted, false, true, RemainingErrors, letter, "Round is already completed.");
		}

		var normalizedLetter = WordValidator.NormalizeLetterForComparison(letter);
		if (string.IsNullOrEmpty(normalizedLetter))
		{
			return new GuessResult(GuessOutcome.InvalidInput, false, false, RemainingErrors, letter, "Only alphabetic letters are allowed.");
		}

		if (_attemptedLetters.Contains(normalizedLetter))
		{
			return new GuessResult(GuessOutcome.RepeatedAttempt, false, false, RemainingErrors, normalizedLetter, "Letter was already attempted.");
		}
		_attemptedLetters.TryAdd(normalizedLetter);

		if (SecretWord.ContainsLetter(normalizedLetter))
		{
			RevealLetter(normalizedLetter);

			if (IsWordSolved())
			{
				State = RoundState.Won;
				_endReason = RoundEndReason.GuessedWord;
				return new GuessResult(GuessOutcome.Correct, true, true, RemainingErrors, normalizedLetter, null);
			}

			return new GuessResult(GuessOutcome.Correct, true, false, RemainingErrors, normalizedLetter, null);
		}

		RemainingErrors--;
		if (RemainingErrors <= 0)
		{
			State = RoundState.Lost;
			_endReason = RoundEndReason.ErrorsExhausted;
			return new GuessResult(GuessOutcome.Incorrect, false, true, RemainingErrors, normalizedLetter, null);
		}

		return new GuessResult(GuessOutcome.Incorrect, false, false, RemainingErrors, normalizedLetter, null);
	}

	internal void Expire()
	{
		if (State == RoundState.InProgress)
		{
			State = RoundState.Lost;
			_endReason = RoundEndReason.TimedOut;
		}
	}

	internal void Abort()
	{
		if (State == RoundState.InProgress)
		{
			State = RoundState.Completed;
		}
	}

	internal RoundResult FinishRound()
	{
		if (State is not (RoundState.Won or RoundState.Lost))
		{
			throw new InvalidOperationException("Only a round with a result can be completed.");
		}

		var outcome = State == RoundState.Won ? RoundOutcome.Won : RoundOutcome.Lost;
		return new RoundResult(
			RoundNumber,
			outcome,
			SecretWord.OriginalWord,
			SecretWord.NormalizedWord,
			MaxErrorsPerRound - RemainingErrors,
			true)
		{
			CompletionReason = _endReason ?? throw new InvalidOperationException("The round completion reason is missing.")
		};
	}

	private bool IsWordSolved()
	{
		var textElements = GetTextElements(SecretWord.OriginalWord);
		return textElements.Select((textElement, index) =>
			_initiallyVisiblePositions.Contains(index)
			|| _revealedLetterValues.Contains(WordValidator.NormalizeLetterForComparison(textElement)))
			.All(isVisible => isVisible);
	}

	private void RevealLetter(string normalizedLetter)
	{
		_revealedLetterValues.Add(normalizedLetter);
		_revealedLetters.Add(normalizedLetter[0]);
	}

	private static bool IsVowel(string normalizedLetter) => normalizedLetter is "a" or "e" or "i" or "o" or "u";

	private static List<string> GetTextElements(string word)
	{
		var textElements = new List<string>();
		var enumerator = StringInfo.GetTextElementEnumerator(word);
		while (enumerator.MoveNext())
		{
			textElements.Add(enumerator.GetTextElement());
		}

		return textElements;
	}
}
