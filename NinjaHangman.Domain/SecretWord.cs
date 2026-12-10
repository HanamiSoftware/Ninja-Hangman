namespace NinjaHangman.Domain;

public sealed class SecretWord
{
	public SecretWord(string originalWord)
	{
		if (string.IsNullOrWhiteSpace(originalWord))
		{
			throw new ArgumentException("Secret word cannot be empty.", nameof(originalWord));
		}

		var validation = WordValidator.Validate(originalWord);
		if (!validation.IsValid)
		{
			throw new ArgumentException(validation.ErrorMessage ?? "Secret word is invalid.", nameof(originalWord));
		}

		OriginalWord = originalWord;
		NormalizedWord = WordValidator.NormalizeForComparison(originalWord);
	}

	public string OriginalWord { get; }

	public string NormalizedWord { get; }

	public bool ContainsLetter(string letter)
	{
		var normalizedLetter = WordValidator.NormalizeForComparison(letter);
		if (string.IsNullOrEmpty(normalizedLetter))
		{
			return false;
		}

		return NormalizedWord.Contains(normalizedLetter, StringComparison.Ordinal);
	}
}
