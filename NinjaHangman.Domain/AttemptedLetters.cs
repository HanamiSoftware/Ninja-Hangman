namespace NinjaHangman.Domain;

public sealed class AttemptedLetters
{
	private readonly HashSet<string> _attempts = new(StringComparer.Ordinal);

	public bool TryAdd(string letter)
	{
		var normalized = Normalize(letter);
		if (string.IsNullOrEmpty(normalized))
		{
			return false;
		}

		return _attempts.Add(normalized);
	}

	public bool Contains(string letter)
	{
		var normalized = Normalize(letter);
		if (string.IsNullOrEmpty(normalized))
		{
			return false;
		}

		return _attempts.Contains(normalized);
	}

	public IReadOnlyCollection<string> Values => _attempts.ToList().AsReadOnly();

	private static string Normalize(string letter)
	{
		if (string.IsNullOrWhiteSpace(letter) || letter.Length != 1)
		{
			return string.Empty;
		}

		return WordValidator.NormalizeForComparison(letter);
	}
}
