using NinjaHangman.Domain;

namespace NinjaHangman.Domain.Tests;

public class RoundTests
{
	private sealed class FakeProfanityValidator : IWordProfanityValidator
	{
		private readonly bool _isAllowed;

		public FakeProfanityValidator(bool isAllowed = true)
		{
			_isAllowed = isAllowed;
		}

		public ValidationResult ValidateProfanity(string word)
		{
			return _isAllowed
				? ValidationResult.Success(word, WordValidator.NormalizeForComparison(word))
				: new ValidationResult(ValidationStatus.ProfanityRejected, word, string.Empty, "Word is blocked.");
		}
	}

	[Fact]
	public void ValidWord_StartsRound()
	{
		var round = CreateSession().StartRound("casa");

		Assert.Equal(RoundState.InProgress, round.State);
	}

	[Fact]
	public void RepeatedAttempt_DoesNotConsumeAnotherTry()
	{
		var session = CreateSession();
		var round = session.StartRound("casa");

		var first = session.Guess("a");
		var second = session.Guess("a");

		Assert.Equal(GuessOutcome.Correct, first.Outcome);
		Assert.Equal(GuessOutcome.RepeatedAttempt, second.Outcome);
		Assert.Equal(6, round.RemainingErrors);
	}

	[Fact]
	public void WrongLetter_ConsumesOneError()
	{
		var session = CreateSession();
		var round = session.StartRound("casa");

		var result = session.Guess("z");

		Assert.Equal(GuessOutcome.Incorrect, result.Outcome);
		Assert.Equal(5, round.RemainingErrors);
	}

	[Fact]
	public void SixthWrongLetter_EndsRoundInLoss()
	{
		var session = CreateSession();
		var round = session.StartRound("casa");

		foreach (var wrongLetter in new[] { "z", "q", "w", "y", "x" })
		{
			var result = session.Guess(wrongLetter);
			Assert.Equal(GuessOutcome.Incorrect, result.Outcome);
		}

		var finalGuess = session.Guess("v");

		Assert.Equal(GuessOutcome.Incorrect, finalGuess.Outcome);
		Assert.Equal(0, round.RemainingErrors);
		Assert.Equal(RoundState.Lost, round.State);
	}

	[Fact]
	public void CompletingWord_EndsRoundInWin()
	{
		var session = CreateSession();
		var round = session.StartRound("casa");

		Assert.Equal(GuessOutcome.Correct, session.Guess("c").Outcome);
		Assert.Equal(GuessOutcome.Correct, session.Guess("a").Outcome);
		Assert.Equal(GuessOutcome.Correct, session.Guess("s").Outcome);

		Assert.Equal(RoundState.Won, round.State);
	}

	[Fact]
	public void AfterCompletion_AdditionalGuessDoesNotChangeState()
	{
		var session = CreateSession();
		var round = session.StartRound("casa");

		session.Guess("c");
		session.Guess("a");
		session.Guess("s");
		session.Guess("a");
		session.Guess("a");

		var result = session.Guess("z");

		Assert.Equal(GuessOutcome.RoundNotStarted, result.Outcome);
		Assert.Equal(RoundState.Won, round.State);
	}

	[Fact]
	public void AccentEquivalentLetters_AreTreatedAsSameGuess()
	{
		var session = CreateSession();
		var round = session.StartRound("caffè");

		var first = session.Guess("e");
		var second = session.Guess("è");

		Assert.Equal(GuessOutcome.Correct, first.Outcome);
		Assert.Equal(GuessOutcome.RepeatedAttempt, second.Outcome);
	}

	[Fact]
	public void ActiveRoundDoesNotExposeSecretOrMutableAttemptStorage()
	{
		var session = CreateSession();
		var round = session.StartRound("caffè");
		var publicProperties = typeof(Round).GetProperties();

		Assert.DoesNotContain(publicProperties, property =>
			property.Name == "SecretWord" || property.PropertyType == typeof(SecretWord));

		session.Guess("c");
		var exposedAttempts = round.AttemptedLetters;
		var mutableCollection = Assert.IsAssignableFrom<ICollection<string>>(exposedAttempts);
		Assert.True(mutableCollection.IsReadOnly);
		Assert.Throws<NotSupportedException>(() => mutableCollection.Add("è"));
		Assert.Contains("c", exposedAttempts);
		Assert.DoesNotContain("è", exposedAttempts);
		Assert.Equal(GuessOutcome.RepeatedAttempt, session.Guess("c").Outcome);
	}

	private static GameSession CreateSession() => new(new FakeProfanityValidator());
}
