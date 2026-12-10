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
		foreach (var ch in decomposed)
		{
			var category = CharUnicodeInfo.GetUnicodeCategory(ch);
			if (category == UnicodeCategory.NonSpacingMark)
			{
				continue;
			}

			if (!char.IsLetter(ch))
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

		foreach (var ch in decomposed)
		{
			var category = CharUnicodeInfo.GetUnicodeCategory(ch);
			if (category == UnicodeCategory.NonSpacingMark)
			{
				continue;
			}

			if (char.IsLetter(ch))
			{
				builder.Append(char.ToLowerInvariant(ch));
			}
		}

		return builder.ToString();
	}
}
