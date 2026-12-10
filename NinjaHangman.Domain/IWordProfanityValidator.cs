namespace NinjaHangman.Domain;

public interface IWordProfanityValidator
{
	ValidationResult ValidateProfanity(string word);
}
