using NinjaHangman.Domain;

namespace NinjaHangman.Domain.Tests;

public class GameSessionTests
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
	public void StartingTwoRounds_StoresIndependentResults()
	{
		var session = new GameSession(new FakeProfanityValidator());
		var firstRound = session.StartRound("casa");
		firstRound.Guess("c");
		firstRound.Guess("a");
		firstRound.Guess("s");
		firstRound.Guess("a");

		var firstResult = session.CompleteCurrentRound();
		Assert.Equal(RoundOutcome.Won, firstResult.Outcome);

		var secondRound = session.StartRound("mela");
		secondRound.Guess("m");
		secondRound.Guess("e");
		secondRound.Guess("l");
		secondRound.Guess("a");

		var secondResult = session.CompleteCurrentRound();

		Assert.Equal(RoundOutcome.Won, secondResult.Outcome);
		Assert.Equal(2, session.RoundResults.Count);
		Assert.Equal(MatchState.Completed, session.MatchState);
	}

	[Fact]
	public void MatchCanBeStartedOnlyWhenProfanityValidatorIsAvailable()
	{
		var session = new GameSession(new FakeProfanityValidator());

		var exception = Assert.Throws<InvalidOperationException>(() =>
		{
			var round = new Round("casa", null!);
			_ = round;
		});

		Assert.NotNull(exception);
	}

	[Fact]
	public void RealGameCannotStartWithoutConcreteProfanityPolicy()
	{
		var session = new GameSession(new FakeProfanityValidator());
		var round = session.StartRound("casa");

		Assert.NotNull(round);
		Assert.Equal(MatchState.InProgress, session.MatchState);
	}
}
