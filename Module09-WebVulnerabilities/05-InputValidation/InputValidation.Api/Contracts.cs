using System.ComponentModel.DataAnnotations;

namespace InputValidation.Api;

// 3- The request has only the fields that a caller may send, and each one has its rules.
public record RegisterRequest(
    [Required, EmailAddress, StringLength(100), UniqueEmail] string Email,
    [Required, StringLength(50, MinimumLength = 2)] string Name,
    [Range(18, 120)] int Age,
    // "bool" would turn a missing value into false. "bool?" with Required notices it.
    [Required] bool? AcceptsTerms);

public record UserResponse(int Id, string Name, bool IsAdmin);

// 4- An own rule that asks the data store. Asynchronous rules are new in .NET 11.
public class UniqueEmailAttribute : AsyncValidationAttribute
{
    protected override async Task<ValidationResult?> IsValidAsync(
        object? value, ValidationContext context, CancellationToken cancellationToken)
    {
        var store = context.GetRequiredService<UserStore>();
        return value is string email && await store.EmailExistsAsync(email, cancellationToken)
            ? new ValidationResult("This email is already registered.")
            : ValidationResult.Success;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext context) =>
        throw new InvalidOperationException("Use the asynchronous check.");
}
