using System.ComponentModel.DataAnnotations;

namespace AppMvc.ViewModels;

public class EditAddress
{
    public Guid FriendId { get; set; }
    public AddressIM AddressInput { get; set; } = new();

    public class AddressIM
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
}
