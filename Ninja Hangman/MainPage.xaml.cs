using System.Globalization;
using NinjaHangman.Domain;

namespace Ninja_Hangman;

public partial class MainPage : ContentPage
{
    private const string WordListResourceName = "NinjaHangman.Domain.words.txt";
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    private readonly FileWordProfanityValidator _profanityValidator = new();
    private readonly IDispatcherTimer _countdownTimer;
    private IReadOnlyList<string>? _words;
    private SinglePlayerGame? _game;

    public MainPage()
    {
        InitializeComponent();
        _countdownTimer = Dispatcher.CreateTimer();
        _countdownTimer.Interval = TimeSpan.FromMilliseconds(250);
        _countdownTimer.Tick += OnCountdownTick;
        CreateKeyboard();
    }

    private void CreateKeyboard()
    {
        foreach (var letter in Alphabet)
        {
            var button = new Button
            {
                Text = letter.ToString(),
                FontSize = 16,
                Padding = 0,
                WidthRequest = 42,
                HeightRequest = 48,
                Margin = new Thickness(3)
            };
            button.Clicked += OnLetterClicked;
            KeyboardLayout.Children.Add(button);
        }
    }

    private void OnStartGameClicked(object? sender, EventArgs e)
    {
        try
        {
            _words ??= LoadPlayableWords();
            var secretWord = _words[Random.Shared.Next(_words.Count)];
            _game = new SinglePlayerGame(secretWord, _profanityValidator);

            StatusLabel.Text = "Indovina la parola scegliendo una lettera.";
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

    private void OnLetterClicked(object? sender, EventArgs e)
    {
        if (_game is null || sender is not Button button)
        {
            return;
        }

        var guess = _game.Guess(button.Text);
        StatusLabel.Text = guess.Outcome switch
        {
            GuessOutcome.Correct => $"La lettera {button.Text} è presente.",
            GuessOutcome.Incorrect => $"La lettera {button.Text} non è presente.",
            GuessOutcome.RoundTimedOut => "Tempo scaduto.",
            GuessOutcome.InvalidInput => guess.ErrorMessage ?? "Lettera non valida.",
            _ => StatusLabel.Text
        };

        RenderGame();
    }

    private void OnCountdownTick(object? sender, EventArgs e)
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

        var attemptedLetters = _game.AttemptedLetters.ToHashSet(StringComparer.Ordinal);
        var isInProgress = _game.State == RoundState.InProgress;
        foreach (var button in KeyboardLayout.Children.OfType<Button>())
        {
            var normalizedLetter = WordValidator.NormalizeLetterForComparison(button.Text);
            button.IsEnabled = isInProgress && !attemptedLetters.Contains(normalizedLetter);
        }

        if (isInProgress)
        {
            return;
        }

        _countdownTimer.Stop();
        ResultLabel.Text = _game.State == RoundState.Won
            ? $"Hai vinto! La parola era {_game.CompletedWord}."
            : _game.RemainingErrors == 0
                ? $"Hai esaurito i tentativi. La parola era {_game.CompletedWord}."
                : $"Tempo scaduto. La parola era {_game.CompletedWord}.";
        ResultLabel.IsVisible = true;
        RestartButton.IsVisible = true;
    }
}
