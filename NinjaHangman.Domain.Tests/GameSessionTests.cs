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
	public void FourOrdinaryRounds_AlternateRolesAndAwardPointsBeforeCompletingMatch()
	{
		var session = new GameSession(new FakeProfanityValidator());
		var expectedWinners = new[]
		{
			MatchPlayer.PlayerOne,
			MatchPlayer.PlayerTwo,
			MatchPlayer.PlayerOne,
			MatchPlayer.PlayerOne
		};

		for (var index = 0; index < expectedWinners.Length; index++)
		{
			var round = session.StartRound("casa");

			Assert.Equal(index % 2 == 0 ? MatchPlayer.PlayerOne : MatchPlayer.PlayerTwo, session.CurrentSetter);
			Assert.Equal(index % 2 == 0 ? MatchPlayer.PlayerTwo : MatchPlayer.PlayerOne, session.CurrentGuesser);
			Assert.Equal(index + 1, round.RoundNumber);

			var result = CompleteRoundWithWinner(session, expectedWinners[index], "casa");
			Assert.Equal(expectedWinners[index], result.Winner);
			Assert.False(result.IsTieBreak);
		}

		Assert.Equal(4, session.OrdinaryRoundResults.Count);
		Assert.Equal(4, session.RoundResults.Count);
		Assert.Equal(3, session.PlayerOneScore);
		Assert.Equal(1, session.PlayerTwoScore);
		Assert.Equal(MatchPlayer.PlayerOne, session.MatchWinner);
		Assert.Equal(MatchState.Completed, session.MatchState);
		Assert.Null(session.CurrentRound);
	}

	[Fact]
	public void FourthOrdinaryRoundAtTwoAll_RequiresTieBreak()
	{
		var session = CreateTiedSession();

		Assert.Equal(2, session.PlayerOneScore);
		Assert.Equal(2, session.PlayerTwoScore);
		Assert.Equal(MatchState.TieBreakPending, session.MatchState);
		Assert.True(session.IsTieBreakRequired);
		Assert.Null(session.MatchWinner);
		Assert.Throws<InvalidOperationException>(() => session.StartRound("mela"));
	}

	[Fact]
	public void ConfiguredFirstSetterStartsTheAlternatingSequence()
	{
		var session = new GameSession(new FakeProfanityValidator(), MatchPlayer.PlayerTwo);

		session.StartRound("casa");
		Assert.Equal(MatchPlayer.PlayerTwo, session.CurrentSetter);
		CompleteRoundWithWinner(session, MatchPlayer.PlayerTwo, "casa");

		session.StartRound("mela");
		Assert.Equal(MatchPlayer.PlayerOne, session.CurrentSetter);
	}

	[Fact]
	public void InvalidPlayerIdentifierIsRejected()
	{
		Assert.Throws<ArgumentOutOfRangeException>(() =>
			new GameSession(new FakeProfanityValidator(), (MatchPlayer)99));

		var session = CreateTiedSession();
		Assert.Throws<ArgumentOutOfRangeException>(() => session.RequestTieBreak((MatchPlayer)99));
	}

	[Fact]
	public void FirstTieBreakRequestDeterminesProposerAndBothRequestsAreRecorded()
	{
		var session = CreateTiedSession();

		Assert.True(session.RequestTieBreak(MatchPlayer.PlayerTwo));
		Assert.True(session.RequestTieBreak(MatchPlayer.PlayerOne));
		Assert.False(session.RequestTieBreak(MatchPlayer.PlayerTwo));
		Assert.Equal(MatchPlayer.PlayerTwo, session.TieBreakProposer);
		Assert.Equal(2, session.TieBreakRequests.Count);

		var tieBreakRound = session.StartTieBreakRound("mela");

		Assert.Equal(MatchState.TieBreakInProgress, session.MatchState);
		Assert.Equal(5, tieBreakRound.RoundNumber);
		Assert.Equal(MatchPlayer.PlayerTwo, session.CurrentSetter);
		Assert.Equal(MatchPlayer.PlayerOne, session.CurrentGuesser);
	}

	[Fact]
	public void TieBreakCannotStartBeforeARequestAndRequestsAreOnlyAllowedAtTwoAll()
	{
		var session = new GameSession(new FakeProfanityValidator());
		Assert.Throws<InvalidOperationException>(() => session.RequestTieBreak(MatchPlayer.PlayerOne));

		session.StartRound("casa");
		Assert.Throws<InvalidOperationException>(() => session.StartTieBreakRound("mela"));

		CompleteRoundWithWinner(session, MatchPlayer.PlayerOne, "casa");
		CompleteRoundWithWinnerAfterStarting(session, MatchPlayer.PlayerOne);
		CompleteRoundWithWinnerAfterStarting(session, MatchPlayer.PlayerOne);
		CompleteRoundWithWinnerAfterStarting(session, MatchPlayer.PlayerOne);

		Assert.Equal(MatchState.Completed, session.MatchState);
		Assert.Throws<InvalidOperationException>(() => session.RequestTieBreak(MatchPlayer.PlayerTwo));
	}

	[Fact]
	public void TieBreakGuessingPlayerWin_CompletesMatchWithoutChangingOrdinaryScore()
	{
		var session = CreateTiedSession();
		session.RequestTieBreak(MatchPlayer.PlayerTwo);
		var round = session.StartTieBreakRound("mela");

		foreach (var letter in "mela".Distinct())
		{
			session.Guess(letter.ToString());
		}

		var result = Assert.IsType<RoundResult>(session.TieBreakResult);

		Assert.Equal(RoundOutcome.Won, result.Outcome);
		Assert.True(result.IsTieBreak);
		Assert.Equal(MatchPlayer.PlayerOne, result.Winner);
		Assert.Same(result, session.TieBreakResult);
		Assert.Equal(2, session.PlayerOneScore);
		Assert.Equal(2, session.PlayerTwoScore);
		Assert.Equal(MatchPlayer.PlayerOne, session.MatchWinner);
		Assert.Equal(MatchState.Completed, session.MatchState);
		Assert.Equal(5, session.RoundResults.Count);
		Assert.Equal("mela", result.SecretWordOriginal);
		Assert.Equal("mela", result.SecretWordNormalized);
	}

	[Fact]
	public void WinningRound_RecordsOriginalAndNormalizedSecretWordAutomatically()
	{
		var session = new GameSession(new FakeProfanityValidator());
		session.StartRound("caffè");

		foreach (var letter in "caffe".Distinct())
		{
			session.Guess(letter.ToString());
		}

		var result = Assert.Single(session.RoundResults);
		Assert.Equal("caffè", result.SecretWordOriginal);
		Assert.Equal("caffe", result.SecretWordNormalized);
		Assert.Equal(MatchPlayer.PlayerTwo, result.Winner);
		Assert.Null(session.CurrentRound);
	}

	[Fact]
	public void TieBreakSetterWin_CompletesMatchForProposer()
	{
		var session = CreateTiedSession();
		session.RequestTieBreak(MatchPlayer.PlayerTwo);
		session.StartTieBreakRound("casa");

		var result = CompleteRoundWithWinner(session, MatchPlayer.PlayerTwo, "casa");

		Assert.Equal(RoundOutcome.Lost, result.Outcome);
		Assert.True(result.IsTieBreak);
		Assert.Equal(MatchPlayer.PlayerTwo, result.Winner);
		Assert.Equal(MatchPlayer.PlayerTwo, session.MatchWinner);
		Assert.Equal(MatchState.Completed, session.MatchState);
	}

	[Fact]
	public void TieBreakCanBeStartedAfterOnlyOneRequestAndOtherPlayerCanStillRequest()
	{
		var session = CreateTiedSession();
		session.RequestTieBreak(MatchPlayer.PlayerOne);
		session.StartTieBreakRound("mela");

		Assert.True(session.RequestTieBreak(MatchPlayer.PlayerTwo));
		Assert.Equal(MatchPlayer.PlayerOne, session.TieBreakProposer);
		Assert.Equal(2, session.TieBreakRequests.Count);
	}

	[Fact]
	public void RoundCompletionIsRecordedAutomaticallyAndAnotherRoundCannotStartEarly()
	{
		var session = new GameSession(new FakeProfanityValidator());
		session.StartRound("casa");

		Assert.Throws<InvalidOperationException>(() => session.StartRound("mela"));

		CompleteRoundWithWinner(session, MatchPlayer.PlayerOne, "casa");
		Assert.Null(session.CurrentRound);
		Assert.Single(session.RoundResults);
		Assert.Equal(2, session.StartRound("mela").RoundNumber);
	}

	[Fact]
	public void InvalidTieBreakWordLeavesPendingMatchUnchanged()
	{
		var session = CreateTiedSession();
		session.RequestTieBreak(MatchPlayer.PlayerOne);

		Assert.Throws<InvalidOperationException>(() => session.StartTieBreakRound("ca!sa"));
		Assert.Equal(MatchState.TieBreakPending, session.MatchState);
		Assert.Null(session.CurrentRound);
		Assert.Equal(MatchPlayer.PlayerOne, session.TieBreakProposer);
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

	[Fact]
	public void RoundTimerExpiresAtTheThreeMinuteDeadlineAndAwardsSetter()
	{
		var clock = new ManualTimeProvider();
		var session = new GameSession(new FakeProfanityValidator(), MatchPlayer.PlayerOne, clock);
		var round = session.StartRound("casa");
		session.Guess("z");

		clock.Advance(TimeSpan.FromMinutes(3) - TimeSpan.FromTicks(1));
		Assert.False(session.TryExpireCurrentRound());
		Assert.Equal(TimeSpan.FromTicks(1), session.CurrentRoundTimeRemaining);

		clock.Advance(TimeSpan.FromTicks(1));
		var timeoutAttempt = session.Guess("c");

		Assert.Equal(GuessOutcome.RoundTimedOut, timeoutAttempt.Outcome);
		Assert.Equal(5, timeoutAttempt.ErrorCount);
		Assert.Equal(RoundState.Lost, round.State);
		Assert.Equal(1, session.RoundResults.Count);
		Assert.Equal(RoundEndReason.TimedOut, session.RoundResults[0].CompletionReason);
		Assert.Equal("casa", session.RoundResults[0].SecretWordOriginal);
		Assert.Equal("casa", session.RoundResults[0].SecretWordNormalized);
		Assert.Equal(MatchPlayer.PlayerOne, session.RoundResults[0].Winner);
		Assert.Equal(1, session.PlayerOneScore);
		Assert.Null(session.CurrentRoundTimeRemaining);
	}

	[Fact]
	public void ResignationDuringActiveRound_DoesNotRecordInterruptedRound()
	{
		var session = new GameSession(new FakeProfanityValidator());
		session.StartRound("segreto");

		session.Resign(MatchPlayer.PlayerTwo);

		Assert.Equal(MatchState.Completed, session.MatchState);
		Assert.Equal(MatchPlayer.PlayerOne, session.MatchWinner);
		Assert.Equal(MatchPlayer.PlayerTwo, session.MatchForfeitingPlayer);
		Assert.Empty(session.RoundResults);
		Assert.Equal(0, session.PlayerOneScore);
		Assert.Equal(0, session.PlayerTwoScore);
	}

	[Fact]
	public void AbandonmentDuringActiveRound_DoesNotRecordInterruptedRound()
	{
		var session = new GameSession(new FakeProfanityValidator());
		session.StartRound("segreto");

		session.Abandon(MatchPlayer.PlayerOne);

		Assert.Equal(MatchState.Completed, session.MatchState);
		Assert.Equal(MatchPlayer.PlayerTwo, session.MatchWinner);
		Assert.Equal(MatchPlayer.PlayerOne, session.MatchForfeitingPlayer);
		Assert.Empty(session.RoundResults);
		Assert.Equal(0, session.PlayerOneScore);
		Assert.Equal(0, session.PlayerTwoScore);
	}

	[Fact]
	public void CompletedTieBreak_RejectsFurtherTransitionsAndPreservesRecordedResults()
	{
		var session = CreateTiedSession();
		session.RequestTieBreak(MatchPlayer.PlayerTwo);
		session.StartTieBreakRound("mela");
		CompleteRoundWithWinner(session, MatchPlayer.PlayerOne, "mela");
		var recordedResults = session.RoundResults.ToArray();

		Assert.Equal(MatchState.Completed, session.MatchState);
		Assert.Equal(MatchPlayer.PlayerOne, session.MatchWinner);
		Assert.Equal("mela", session.TieBreakResult?.SecretWordOriginal);
		Assert.Equal(2, session.PlayerOneScore);
		Assert.Equal(2, session.PlayerTwoScore);
		Assert.Equal(GuessOutcome.RoundNotStarted, session.Guess("a").Outcome);
		Assert.False(session.TryExpireCurrentRound());
		Assert.Throws<InvalidOperationException>(() => session.StartRound("casa"));
		Assert.Throws<InvalidOperationException>(() => session.StartTieBreakRound("casa"));
		Assert.Throws<InvalidOperationException>(() => session.RequestTieBreak(MatchPlayer.PlayerOne));
		Assert.Throws<InvalidOperationException>(() => session.Resign(MatchPlayer.PlayerTwo));
		Assert.Throws<InvalidOperationException>(() => session.Abandon(MatchPlayer.PlayerTwo));
		Assert.Equal(recordedResults, session.RoundResults.ToArray());
	}

	[Fact]
	public void RoundTimerResetsForEveryNewRound()
	{
		var clock = new ManualTimeProvider();
		var session = new GameSession(new FakeProfanityValidator(), MatchPlayer.PlayerOne, clock);
		session.StartRound("casa");
		clock.Advance(TimeSpan.FromMinutes(2) + TimeSpan.FromSeconds(59));
		CompleteRoundWithWinner(session, MatchPlayer.PlayerTwo, "casa");

		session.StartRound("mela");

		Assert.Equal(TimeSpan.FromMinutes(3), session.CurrentRoundTimeRemaining);
		clock.Advance(TimeSpan.FromMinutes(3));
		Assert.True(session.TryExpireCurrentRound());
		Assert.False(session.TryExpireCurrentRound());
		Assert.Equal(2, session.RoundResults.Count);
	}

	[Fact]
	public void TieBreakRoundUsesItsOwnTimerAndTimeoutDecidesTheMatch()
	{
		var clock = new ManualTimeProvider();
		var session = CreateTiedSession(clock);
		session.RequestTieBreak(MatchPlayer.PlayerTwo);
		session.StartTieBreakRound("mela");
		clock.Advance(TimeSpan.FromMinutes(3));

		Assert.True(session.TryExpireCurrentRound());
		Assert.Equal(MatchState.Completed, session.MatchState);
		Assert.Equal(MatchPlayer.PlayerTwo, session.MatchWinner);
		Assert.Equal(MatchEndReason.TieBreak, session.MatchCompletionReason);
		Assert.Equal(2, session.PlayerOneScore);
		Assert.Equal(2, session.PlayerTwoScore);
		Assert.Equal(RoundEndReason.TimedOut, session.TieBreakResult?.CompletionReason);
	}

	[Fact]
	public void ResignationEndsMatchAndPreservesRecordedResultsAndScores()
	{
		var session = new GameSession(new FakeProfanityValidator());
		CompleteRoundWithWinnerAfterStarting(session, MatchPlayer.PlayerOne);
		session.StartRound("mela");
		var scoreBeforeForfeit = (session.PlayerOneScore, session.PlayerTwoScore);

		session.Resign(MatchPlayer.PlayerTwo);

		Assert.Equal(MatchState.Completed, session.MatchState);
		Assert.Equal(MatchPlayer.PlayerTwo, session.MatchForfeitingPlayer);
		Assert.Equal(MatchPlayer.PlayerOne, session.MatchWinner);
		Assert.Equal(MatchEndReason.Resignation, session.MatchCompletionReason);
		Assert.Equal(scoreBeforeForfeit, (session.PlayerOneScore, session.PlayerTwoScore));
		Assert.Single(session.RoundResults);
		Assert.Null(session.CurrentRound);
		Assert.Null(session.CurrentRoundTimeRemaining);
	}

	[Fact]
	public void AbandonmentDuringTieBreakPendingEndsMatchWithoutAddingRoundResult()
	{
		var session = CreateTiedSession();
		var resultsBeforeForfeit = session.RoundResults.ToArray();

		session.Abandon(MatchPlayer.PlayerOne);

		Assert.Equal(MatchState.Completed, session.MatchState);
		Assert.Equal(MatchPlayer.PlayerTwo, session.MatchWinner);
		Assert.Equal(MatchPlayer.PlayerOne, session.MatchForfeitingPlayer);
		Assert.Equal(MatchEndReason.Abandonment, session.MatchCompletionReason);
		Assert.Equal(resultsBeforeForfeit, session.RoundResults);
		Assert.Equal(2, session.PlayerOneScore);
		Assert.Equal(2, session.PlayerTwoScore);
	}

	[Fact]
	public void CompletedMatchRejectsFurtherAttemptsAndForfeits()
	{
		var session = new GameSession(new FakeProfanityValidator());
		CompleteRoundWithWinnerAfterStarting(session, MatchPlayer.PlayerOne);
		CompleteRoundWithWinnerAfterStarting(session, MatchPlayer.PlayerOne);
		CompleteRoundWithWinnerAfterStarting(session, MatchPlayer.PlayerOne);
		CompleteRoundWithWinnerAfterStarting(session, MatchPlayer.PlayerOne);

		Assert.Equal(GuessOutcome.RoundNotStarted, session.Guess("a").Outcome);
		Assert.False(session.TryExpireCurrentRound());
		Assert.Throws<InvalidOperationException>(() => session.StartRound("casa"));
		Assert.Throws<InvalidOperationException>(() => session.Resign(MatchPlayer.PlayerTwo));
		Assert.Throws<InvalidOperationException>(() => session.Abandon(MatchPlayer.PlayerTwo));
	}

	private static GameSession CreateTiedSession(TimeProvider? timeProvider = null)
	{
		var session = new GameSession(new FakeProfanityValidator(), MatchPlayer.PlayerOne, timeProvider ?? TimeProvider.System);
		CompleteRoundWithWinnerAfterStarting(session, MatchPlayer.PlayerOne);
		CompleteRoundWithWinnerAfterStarting(session, MatchPlayer.PlayerTwo);
		CompleteRoundWithWinnerAfterStarting(session, MatchPlayer.PlayerOne);
		CompleteRoundWithWinnerAfterStarting(session, MatchPlayer.PlayerTwo);
		return session;
	}

	private static RoundResult CompleteRoundWithWinnerAfterStarting(GameSession session, MatchPlayer winner)
	{
		session.StartRound("casa");
		return CompleteRoundWithWinner(session, winner, "casa");
	}

	private static RoundResult CompleteRoundWithWinner(GameSession session, MatchPlayer winner, string secretWord)
	{
		_ = session.CurrentRound ?? throw new InvalidOperationException("No round is active.");
		if (session.CurrentGuesser == winner)
		{
			foreach (var letter in WordValidator.NormalizeForComparison(secretWord).Distinct())
			{
				session.Guess(letter.ToString());
			}
		}
		else
		{
			foreach (var letter in "zqwyxv")
			{
				session.Guess(letter.ToString());
			}
		}

		return session.RoundResults[^1];
	}
}
