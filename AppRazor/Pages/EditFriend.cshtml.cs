using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Services.Interfaces;

namespace AppRazor.Pages;

public class EditFriendModel(IFriendsService friends) : PageModel
{
    [BindProperty] public FriendForm Input { get; set; } = new();
    public Guid FriendId { get; private set; }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        try
        {
            var friend = (await friends.ReadFriendAsync(id, false)).Item;
            FriendId = id;
            Input = new FriendForm { FirstName = friend.FirstName, LastName = friend.LastName, Email = friend.Email, Birthday = friend.Birthday };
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
            var dto = new FriendCuDto(friend) { FirstName = Input.FirstName.Trim(), LastName = Input.LastName.Trim(), Email = Input.Email.Trim(), Birthday = Input.Birthday };
            dto.EnsureValidity();
            await friends.UpdateFriendAsync(dto);
            return RedirectToPage("/ViewFriend", new { id });
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }
    }
}
