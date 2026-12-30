using System.ComponentModel.DataAnnotations;

namespace AppRazor.Pages;

public class FriendForm : IValidatableObject
{
    [Required, StringLength(100), RegularExpression(@"^[a-zA-Z0-9\s]*$", ErrorMessage = "Use letters, numbers, and spaces.")]
    public string FirstName { get; set; }
    [Required, StringLength(100), RegularExpression(@"^[a-zA-Z0-9\s]*$", ErrorMessage = "Use letters, numbers, and spaces.")]
    public string LastName { get; set; }
    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; }
    [DataType(DataType.Date)]
    public DateTime? Birthday { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Birthday is { } birthday && (birthday.Year < 1900 || birthday.Date > DateTime.Today))
            yield return new ValidationResult("Birthday must be between 1900 and today.", [nameof(Birthday)]);
    }
}

public class AddressForm
{
    [Required, StringLength(200), RegularExpression(@"^[a-zA-ZåäöÅÄÖ0-9\s]*$", ErrorMessage = "Use letters, numbers, and spaces.")]
    public string StreetAddress { get; set; }
    [Range(1, 999999999)]
    public int ZipCode { get; set; }
    [Required, StringLength(100), RegularExpression(@"^[a-zA-ZåäöÅÄÖ0-9\s]*$", ErrorMessage = "Use letters, numbers, and spaces.")]
    public string City { get; set; }
    [Required, StringLength(100), RegularExpression(@"^[a-zA-ZåäöÅÄÖ0-9\s]*$", ErrorMessage = "Use letters, numbers, and spaces.")]
    public string Country { get; set; }
}
