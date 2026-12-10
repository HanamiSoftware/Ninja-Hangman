namespace NinjaHangman.Domain;

public enum ValidationStatus
{
	Valid,
	InvalidLength,
	InvalidCharacters,
	ProfanityRejected,
	ValidationUnavailable
}

public sealed record ValidationResult(
	ValidationStatus Status,
	string OriginalWord,
	string NormalizedWord,
	string? ErrorMessage = null)
{
	public bool IsValid => Status == ValidationStatus.Valid;

	public static ValidationResult Success(string originalWord, string normalizedWord) =>
		new(ValidationStatus.Valid, originalWord, normalizedWord);

	public static ValidationResult Failure(ValidationStatus status, string originalWord, string? errorMessage = null) =>
		new(status, originalWord, string.Empty, errorMessage);
}
