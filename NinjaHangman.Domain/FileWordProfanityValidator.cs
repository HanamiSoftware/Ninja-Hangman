namespace NinjaHangman.Domain;

public sealed class FileWordProfanityValidator : IWordProfanityValidator
{
	public const string DictionaryFileName = "italian-profanity.txt";
	private const string DictionaryResourceName = "NinjaHangman.Domain.italian-profanity.txt";

	private readonly HashSet<string> _blockedWords = new(StringComparer.Ordinal);
	private readonly string? _unavailableReason;

	public FileWordProfanityValidator()
	{
		try
		{
			using var stream = typeof(FileWordProfanityValidator).Assembly.GetManifestResourceStream(DictionaryResourceName);
			if (stream is null)
			{
				_unavailableReason = $"Embedded profanity dictionary '{DictionaryResourceName}' is unavailable.";
				return;
			}

			using var reader = new StreamReader(stream);
			_unavailableReason = LoadDictionary(reader, DictionaryResourceName);
		}
		catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException or System.Security.SecurityException)
		{
			_unavailableReason = $"Embedded profanity dictionary '{DictionaryResourceName}' is unavailable: {exception.Message}";
		}
	}

	public FileWordProfanityValidator(string dictionaryPath)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(dictionaryPath);

		try
		{
			using var reader = File.OpenText(dictionaryPath);
			_unavailableReason = LoadDictionary(reader, dictionaryPath);
		}
		catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException or System.Security.SecurityException)
		{
			_unavailableReason = $"Profanity dictionary '{dictionaryPath}' is unavailable: {exception.Message}";
		}
	}

	public ValidationResult ValidateProfanity(string word)
	{
		if (_unavailableReason is not null)
		{
			return ValidationResult.Failure(ValidationStatus.ValidationUnavailable, word, _unavailableReason);
		}

		var normalizedWord = WordValidator.NormalizeForComparison(word);
		return _blockedWords.Contains(normalizedWord)
			? ValidationResult.Failure(ValidationStatus.ProfanityRejected, word, "This word is not allowed.")
			: ValidationResult.Success(word, normalizedWord);
	}

	private string? LoadDictionary(TextReader reader, string dictionarySource)
	{
		var line = reader.ReadLine();
		while (line is not null)
		{
			var entry = line.Trim();
			if (entry.Length > 0 && !entry.StartsWith('#'))
			{
				var validation = WordValidator.Validate(entry);
				if (validation.IsValid)
				{
					_blockedWords.Add(validation.NormalizedWord);
				}
			}

			line = reader.ReadLine();
		}

		return _blockedWords.Count == 0
			? $"Profanity dictionary '{dictionarySource}' contains no supported words."
			: null;
	}
}
