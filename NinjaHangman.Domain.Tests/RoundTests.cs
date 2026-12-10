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
		var round = new Round("casa", new FakeProfanityValidator());

		Assert.Equal(RoundState.InProgress, round.State);
	}

	[Fact]
	public void RepeatedAttempt_DoesNotConsumeAnotherTry()
	{
		var round = new Round("casa", new FakeProfanityValidator());

		var first = round.Guess("a");
		var second = round.Guess("a");

		Assert.Equal(GuessOutcome.Correct, first.Outcome);
		Assert.Equal(GuessOutcome.RepeatedAttempt, second.Outcome);
		Assert.Equal(6, round.RemainingErrors);
	}

	[Fact]
	public void WrongLetter_ConsumesOneError()
	{
		var round = new Round("casa", new FakeProfanityValidator());

		var result = round.Guess("z");

		Assert.Equal(GuessOutcome.Incorrect, result.Outcome);
		Assert.Equal(5, round.RemainingErrors);
	}

	[Fact]
	public void SixthWrongLetter_EndsRoundInLoss()
	{
		var round = new Round("casa", new FakeProfanityValidator());

		foreach (var wrongLetter in new[] { "z", "q", "w", "y", "x" })
		{
			var result = round.Guess(wrongLetter);
			Assert.Equal(GuessOutcome.Incorrect, result.Outcome);
		}

		var finalGuess = round.Guess("v");

		Assert.Equal(GuessOutcome.Incorrect, finalGuess.Outcome);
		Assert.Equal(0, round.RemainingErrors);
		Assert.Equal(RoundState.Lost, round.State);
	}

	[Fact]
	public void CompletingWord_EndsRoundInWin()
	{
		var round = new Round("casa", new FakeProfanityValidator());

		Assert.Equal(GuessOutcome.Correct, round.Guess("c").Outcome);
		Assert.Equal(GuessOutcome.Correct, round.Guess("a").Outcome);
		Assert.Equal(GuessOutcome.Correct, round.Guess("s").Outcome);

		Assert.Equal(RoundState.Won, round.State);
	}

	[Fact]
	public void AfterCompletion_AdditionalGuessDoesNotChangeState()
	{
		var round = new Round("casa", new FakeProfanityValidator());

		round.Guess("c");
		round.Guess("a");
		round.Guess("s");
		round.Guess("a");
		round.Guess("a");

		var result = round.Guess("z");

		Assert.Equal(GuessOutcome.RoundAlreadyCompleted, result.Outcome);
	}

	[Fact]
	public void AccentEquivalentLetters_AreTreatedAsSameGuess()
	{
		var round = new Round("caffè", new FakeProfanityValidator());

		var first = round.Guess("e");
		var second = round.Guess("è");

		Assert.Equal(GuessOutcome.Correct, first.Outcome);
		Assert.Equal(GuessOutcome.RepeatedAttempt, second.Outcome);
	}
}
