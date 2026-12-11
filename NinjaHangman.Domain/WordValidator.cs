using System.Globalization;
using System.Text;

namespace NinjaHangman.Domain;

public static class WordValidator
{
	public const int MinLength = 4;
	public const int MaxLength = 15;

	public static ValidationResult Validate(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return new ValidationResult(ValidationStatus.InvalidCharacters, string.Empty, "Word cannot be null, empty or whitespace.");
		}

		if (value.Length < MinLength || value.Length > MaxLength)
		{
			return new ValidationResult(ValidationStatus.InvalidLength, value, $"Word length must be between {MinLength} and {MaxLength} characters.");
		}

		var decomposed = value.Normalize(NormalizationForm.FormD);
		foreach (var rune in decomposed.EnumerateRunes())
		{
			var category = Rune.GetUnicodeCategory(rune);
			if (category == UnicodeCategory.NonSpacingMark)
			{
				continue;
			}

			if (!Rune.IsLetter(rune))
			{
				return new ValidationResult(ValidationStatus.InvalidCharacters, value, "Only alphabetic letters are allowed.");
			}
		}

		return new ValidationResult(ValidationStatus.Valid, value, NormalizeForComparison(value));
	}

	public static string NormalizeForComparison(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}

		var decomposed = value.Normalize(NormalizationForm.FormD);
		var builder = new StringBuilder();

		foreach (var rune in decomposed.EnumerateRunes())
		{
			var category = Rune.GetUnicodeCategory(rune);
			if (category == UnicodeCategory.NonSpacingMark)
			{
				continue;
			}

			if (Rune.IsLetter(rune))
			{
				builder.Append(Rune.ToLowerInvariant(rune).ToString());
			}
		}

		return builder.ToString();
	}

	public static string NormalizeLetterForComparison(string? value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}

		var textElements = StringInfo.GetTextElementEnumerator(value);
		if (!textElements.MoveNext())
		{
			return string.Empty;
		}

		var textElement = textElements.GetTextElement();
		if (textElements.MoveNext())
		{
			return string.Empty;
		}

		var normalized = NormalizeForComparison(textElement);
		var runes = normalized.EnumerateRunes().ToArray();
		return runes.Length == 1 && Rune.IsLetter(runes[0]) ? normalized : string.Empty;
	}
}
