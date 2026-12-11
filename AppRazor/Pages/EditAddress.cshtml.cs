using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Services.Interfaces;

namespace AppRazor.Pages;

public class EditAddressModel(IFriendsService friends, IAddressesService addresses) : PageModel
{
    [BindProperty] public AddressForm Input { get; set; } = new();
    public Guid FriendId { get; private set; }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        try
        {
            var friend = (await friends.ReadFriendAsync(id, false)).Item;
            if (friend.Address == null) return NotFound();
            FriendId = id;
            Input = new AddressForm { StreetAddress = friend.Address.StreetAddress, ZipCode = friend.Address.ZipCode, City = friend.Address.City, Country = friend.Address.Country };
            return Page();
        }
        catch (ArgumentException) { return NotFound(); }
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        FriendId = id;
        if (!ModelState.IsValid) return Page();
        try
        {
            var friend = (await friends.ReadFriendAsync(id, false)).Item;
            if (friend.Address == null) return NotFound();
            var dto = new AddressCuDto
            {
                StreetAddress = Input.StreetAddress.Trim(),
                ZipCode = Input.ZipCode,
                City = Input.City.Trim(),
                Country = Input.Country.Trim(),
                FriendsId = [id]
            };
            dto.EnsureValidity();

            if (friend.Address.StreetAddress == dto.StreetAddress && friend.Address.ZipCode == dto.ZipCode &&
                friend.Address.City == dto.City && friend.Address.Country == dto.Country)
                return RedirectToPage("/ViewFriend", new { id });

            var existingAddressId = await addresses.FindAddressIdAsync(dto);
            if (existingAddressId.HasValue)
            {
                var friendDto = new FriendCuDto(friend) { AddressId = existingAddressId.Value };
                await friends.UpdateFriendAsync(friendDto);
            }
            else
            {
                await addresses.CreateAddressAsync(dto);
            }
            return RedirectToPage("/ViewFriend", new { id });
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }
    }
}
