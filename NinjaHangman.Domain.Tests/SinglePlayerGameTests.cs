using NinjaHangman.Domain;

namespace NinjaHangman.Domain.Tests;

public class SinglePlayerGameTests
{
	private sealed class FakeProfanityValidator : IWordProfanityValidator
	{
		public ValidationResult ValidateProfanity(string word) =>
			ValidationResult.Success(word, WordValidator.NormalizeForComparison(word));
	}

	[Fact]
	public void InitialPattern_ShowsFirstAndLastLettersAndMasksOtherLettersByKind()
	{
		var game = CreateGame("zebra");

		Assert.Equal("z+--a", game.CurrentPattern);
		Assert.Null(game.CompletedWord);
	}

	[Fact]
	public void GuessingVowel_RevealsItWithoutConsumingAnError()
	{
		var game = CreateGame("zebra");

		var result = game.Guess("e");

		Assert.Equal(GuessOutcome.Correct, result.Outcome);
		Assert.Equal("ze--a", game.CurrentPattern);
		Assert.Equal(6, game.RemainingErrors);
	}

	[Fact]
	public void GuessingLetterAtVisibleEndpoint_RevealsEveryOccurrence()
	{
		var game = CreateGame("BANANA");

		Assert.Equal("B+-+-A", game.CurrentPattern);
		var result = game.Guess("A");

		Assert.Equal(GuessOutcome.Correct, result.Outcome);
		Assert.Equal("Ba-a-a", game.CurrentPattern);
		Assert.Equal(6, game.RemainingErrors);

		result = game.Guess("N");

		Assert.Equal(GuessOutcome.Correct, result.Outcome);
		Assert.Equal(RoundState.Won, game.State);
		Assert.Equal("BANANA", game.CurrentPattern);
	}

	[Theory]
	[InlineData("caffè", "c+--è", "è", "Correct")]
	[InlineData("caffe\u0300", "c+--e\u0300", "è", "Correct")]
public void AccentedWords_PreserveOriginalGlyphsAndAllowGuessingVisibleEndpoint(
		string word,
		string expectedPattern,
		string visibleLetter,
		string expectedOutcome)
	{
		var game = CreateGame(word);

		Assert.Equal(expectedPattern, game.CurrentPattern);
		Assert.Equal(Enum.Parse<GuessOutcome>(expectedOutcome), game.Guess(visibleLetter).Outcome);
		Assert.Equal(6, game.RemainingErrors);
	}

	[Fact]
	public void CompletingWord_RevealsOriginalWordOnlyAfterVictory()
	{
		var game = CreateGame("caffè");

		Assert.Null(game.CompletedWord);
		game.Guess("a");
		var result = game.Guess("f");

		Assert.Equal(GuessOutcome.Correct, result.Outcome);
		Assert.Equal(RoundState.Won, game.State);
		Assert.Equal("caffè", game.CompletedWord);
		Assert.Equal("caffè", game.CurrentPattern);
	}

	[Fact]
	public void SixthIncorrectGuess_LosesAndRevealsWord()
	{
		var game = CreateGame("zebra");
		foreach (var letter in new[] { "q", "w", "x", "y", "v", "u" })
		{
			game.Guess(letter);
		}

		Assert.Equal(RoundState.Lost, game.State);
		Assert.Equal(0, game.RemainingErrors);
		Assert.Equal("zebra", game.CompletedWord);
		Assert.Equal("zebra", game.CurrentPattern);
	}

	[Fact]
	public void GuessAtThreeMinuteDeadline_ExpiresWithoutRealWaiting()
	{
		var clock = new ManualTimeProvider();
		var game = CreateGame("zebra", clock);
		clock.Advance(TimeSpan.FromMinutes(3));

		var result = game.Guess("e");

		Assert.Equal(GuessOutcome.RoundTimedOut, result.Outcome);
		Assert.Equal(RoundState.Lost, game.State);
		Assert.Equal("zebra", game.CompletedWord);
	}

	[Fact]
	public void InitiallyVisibleLetterCanBeGuessedToRevealOtherOccurrences()
	{
		var game = CreateGame("abaca");

		Assert.Equal("a-+-a", game.CurrentPattern);
		var result = game.Guess("a");

		Assert.Equal(GuessOutcome.Correct, result.Outcome);
		Assert.Equal("a-a-a", game.CurrentPattern);
		Assert.Contains("a", game.AttemptedLetters);
		Assert.Equal(6, game.RemainingErrors);
	}

	private static SinglePlayerGame CreateGame(string word, TimeProvider? timeProvider = null) =>
		new(word, new FakeProfanityValidator(), timeProvider);
}
