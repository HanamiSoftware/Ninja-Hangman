using NinjaHangman.Domain;

namespace NinjaHangman.Domain.Tests;

public class FileWordProfanityValidatorTests
{
	[Theory]
	[InlineData("cazzo")]
	[InlineData("CAZZO")]
	[InlineData("càzzo")]
	public void EmbeddedDictionaryWords_AreRejectedAfterNormalization(string word)
	{
		var validator = new FileWordProfanityValidator();

		var result = validator.ValidateProfanity(word);

		Assert.Equal(ValidationStatus.ProfanityRejected, result.Status);
	}

	[Theory]
	[InlineData("casa")]
	[InlineData("cazzaro")]
	public void EmbeddedDictionaryAllowsWordsThatAreNotExactMatches(string word)
	{
		var validator = new FileWordProfanityValidator();

		var result = validator.ValidateProfanity(word);

		Assert.Equal(ValidationStatus.Valid, result.Status);
	}

	[Fact]
	public void DefaultGameSession_LoadsTheEmbeddedProfanityDictionary()
	{
		var allowedSession = new GameSession();
		var round = allowedSession.StartRound("casa");

		Assert.Equal(RoundState.InProgress, round.State);

		var blockedSession = new GameSession();
		var exception = Assert.Throws<InvalidOperationException>(() => blockedSession.StartRound("cazzo"));

		Assert.Contains("not allowed", exception.Message, StringComparison.OrdinalIgnoreCase);
		Assert.Equal(MatchState.NotStarted, blockedSession.MatchState);
	}

	[Fact]
	public void MissingDictionary_BlocksValidationAndGameStartup()
	{
		var missingPath = Path.Combine(Path.GetTempPath(), $"missing-profanity-{Guid.NewGuid():N}.txt");
		var validator = new FileWordProfanityValidator(missingPath);

		var result = validator.ValidateProfanity("casa");
		var session = new GameSession(validator);

		Assert.Equal(ValidationStatus.ValidationUnavailable, result.Status);
		Assert.Throws<InvalidOperationException>(() => session.StartRound("casa"));
		Assert.Equal(MatchState.NotStarted, session.MatchState);
	}

	[Fact]
	public void UnreadableDictionary_BlocksValidation()
	{
		var directoryPath = Path.Combine(Path.GetTempPath(), $"profanity-directory-{Guid.NewGuid():N}");
		Directory.CreateDirectory(directoryPath);

		try
		{
			var validator = new FileWordProfanityValidator(directoryPath);

			var result = validator.ValidateProfanity("casa");

			Assert.Equal(ValidationStatus.ValidationUnavailable, result.Status);
		}
		finally
		{
			Directory.Delete(directoryPath);
		}
	}
}
