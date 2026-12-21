using System.ComponentModel.DataAnnotations;

namespace AppMvc.ViewModels;

public class EditFriend
{
    public Guid FriendId { get; set; }
    public FriendIM FriendInput { get; set; } = new();

    public class FriendIM : IValidatableObject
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
}
