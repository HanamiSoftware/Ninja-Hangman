using System.Globalization;
using NinjaHangman.Domain;

namespace Ninja_Hangman;

public partial class MainPage : ContentPage
{
    private const string WordListResourceName = "NinjaHangman.Domain.words.txt";

    private readonly FileWordProfanityValidator _profanityValidator = new();
    private readonly IDispatcherTimer _countdownTimer;
    private IReadOnlyList<string>? _words;
    private SinglePlayerGame? _game;
    private bool _isProcessingGuess;

    public MainPage()
    {
        InitializeComponent();
#if ANDROID
        GuessEntry.HandlerChanged += OnGuessEntryHandlerChanged;
#endif
        _countdownTimer = Dispatcher.CreateTimer();
        _countdownTimer.Interval = TimeSpan.FromMilliseconds(250);
        _countdownTimer.Tick += OnCountdownTick;
    }

#if ANDROID
    private void OnGuessEntryHandlerChanged(object? sender, EventArgs e)
    {
        if (GuessEntry.Handler?.PlatformView is Android.Widget.EditText nativeEntry)
        {
            nativeEntry.InputType = Android.Text.InputTypes.ClassText | Android.Text.InputTypes.TextFlagNoSuggestions;
        }
    }
#endif

    private void OnStartGameClicked(object? sender, EventArgs e)
    {
        try
        {
            _words ??= LoadPlayableWords();
            var secretWord = _words[Random.Shared.Next(_words.Count)];
            _game = new SinglePlayerGame(secretWord, _profanityValidator);

            StatusLabel.Text = "Indovina la parola inserendo una lettera.";
            GuessEntry.Text = string.Empty;
            GuessEntry.IsEnabled = true;
            ResultArtwork.Source = null;
            ResultArtwork.IsVisible = false;
            GamePanel.IsVisible = true;
            StartButton.IsVisible = false;
            RestartButton.IsVisible = false;
            ResultLabel.IsVisible = false;
            _countdownTimer.Start();
            RenderGame();
        }
        catch (IOException exception)
        {
            StatusLabel.Text = $"Impossibile caricare la lista di parole: {exception.Message}";
        }
        catch (InvalidOperationException exception)
        {
            StatusLabel.Text = $"Impossibile avviare la partita: {exception.Message}";
        }
    }

    private IReadOnlyList<string> LoadPlayableWords()
    {
        using var stream = typeof(SinglePlayerGame).Assembly.GetManifestResourceStream(WordListResourceName)
            ?? throw new InvalidDataException($"Embedded word list '{WordListResourceName}' is unavailable.");
        using var reader = new StreamReader(stream);
        var words = new List<string>();
        string? line;

        while ((line = reader.ReadLine()) is not null)
        {
            var word = line.Trim();
            if (word.Length == 0 || word.StartsWith('#'))
            {
                continue;
            }

            var validation = WordValidator.Validate(word);
            if (!validation.IsValid)
            {
                throw new InvalidDataException($"Embedded word '{word}' is invalid: {validation.ErrorMessage}");
            }

            var profanityValidation = _profanityValidator.ValidateProfanity(word);
            if (profanityValidation.Status == ValidationStatus.ValidationUnavailable)
            {
                throw new InvalidOperationException(profanityValidation.ErrorMessage ?? "The profanity dictionary is unavailable.");
            }

            if (profanityValidation.IsValid)
            {
                words.Add(word);
            }
        }

        return words.Count > 0
            ? words
            : throw new InvalidDataException("The embedded word list contains no playable words.");
    }

    private async void OnGuessTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_isProcessingGuess || string.IsNullOrEmpty(e.NewTextValue))
        {
            return;
        }

        _isProcessingGuess = true;
        try
        {
            var enteredText = e.NewTextValue;
            var normalizedLetter = WordValidator.NormalizeLetterForComparison(enteredText);
            if (string.IsNullOrEmpty(normalizedLetter))
            {
                StatusLabel.Text = "Inserisci una sola lettera.";
                return;
            }

            if (_game is null || _game.State != RoundState.InProgress)
            {
                RenderGame();
                return;
            }

            var guess = _game.Guess(enteredText);
            var letter = guess.Letter ?? enteredText;
            StatusLabel.Text = guess.Outcome switch
            {
                GuessOutcome.Correct => $"La lettera {letter} e presente.",
                GuessOutcome.Incorrect => $"La lettera {letter} non e presente.",
                GuessOutcome.RepeatedAttempt => $"La lettera {letter} e gia stata provata.",
                GuessOutcome.RoundTimedOut => "Tempo scaduto.",
                GuessOutcome.InvalidInput => guess.ErrorMessage ?? "Inserisci una sola lettera.",
                _ => StatusLabel.Text
            };

            RenderGame();
            if (_game.State != RoundState.InProgress)
            {
                await GuessEntry.HideSoftInputAsync(CancellationToken.None);
                GuessEntry.Unfocus();
            }
        }
        finally
        {
            GuessEntry.Text = string.Empty;
            if (_game?.State == RoundState.InProgress)
            {
                GuessEntry.Focus();
            }

            _isProcessingGuess = false;
        }
    }

    private async void OnCountdownTick(object? sender, EventArgs e)
    {
        if (_game is null || _game.State != RoundState.InProgress)
        {
            _countdownTimer.Stop();
            return;
        }

        _game.TryExpire();
        RenderGame();

        if (_game.State != RoundState.InProgress)
        {
            _countdownTimer.Stop();
            await GuessEntry.HideSoftInputAsync(CancellationToken.None);
            GuessEntry.Unfocus();
        }
    }

    private void RenderGame()
    {
        if (_game is null)
        {
            return;
        }

        PatternLabel.Text = _game.CurrentPattern;
        ErrorsLabel.Text = $"Errori rimanenti: {_game.RemainingErrors} / 6";
        var remainingSeconds = Math.Max(0, (int)Math.Ceiling(_game.TimeRemaining.TotalSeconds));
        TimerLabel.Text = TimeSpan.FromSeconds(remainingSeconds).ToString(@"mm\:ss", CultureInfo.InvariantCulture);

        var isInProgress = _game.State == RoundState.InProgress;
        GuessEntry.IsEnabled = isInProgress;

        if (isInProgress)
        {
            return;
        }

        _countdownTimer.Stop();
        ResultArtwork.Source = _game.State == RoundState.Won
            ? "screen_victory.png"
            : "screen_defeat.png";
        ResultArtwork.IsVisible = true;
        ResultLabel.Text = _game.State == RoundState.Won
            ? $"Hai vinto! La parola era {_game.CompletedWord}."
            : _game.RemainingErrors == 0
                ? $"Hai esaurito i tentativi. La parola era {_game.CompletedWord}."
                : $"Tempo scaduto. La parola era {_game.CompletedWord}.";
        ResultLabel.IsVisible = true;
        RestartButton.IsVisible = true;
    }
}
