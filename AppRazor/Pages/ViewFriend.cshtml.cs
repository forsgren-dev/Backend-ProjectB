using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages;

public class ViewFriendModel(IFriendsService friends, IPetsService pets, IQuotesService quotes) : PageModel
{
    public IFriend Friend { get; private set; }
    public string Error { get; private set; }
    public List<IQuote> AvailableQuotes { get; private set; } = [];
    [BindProperty] public List<Guid> SelectedQuoteIds { get; set; } = [];

    public async Task<IActionResult> OnGetAsync(Guid id) => await LoadAsync(id);

    private async Task<IActionResult> LoadAsync(Guid id)
    {
        try
        {
            Friend = (await friends.ReadFriendAsync(id, false)).Item;
            AvailableQuotes = await quotes.ReadAvailableQuotesAsync(id);
            return Page();
        }
        catch (ArgumentException) { return NotFound(); }
    }

    public async Task<IActionResult> OnPostAddQuotesAsync(Guid id)
    {
        try
        {
            var friend = (await friends.ReadFriendAsync(id, false)).Item;
            if (!ModelState.IsValid || SelectedQuoteIds == null || SelectedQuoteIds.Count == 0)
                throw new ArgumentException("Select at least one quote to add.");

            var available = await quotes.ReadAvailableQuotesAsync(id);
            var dto = new FriendCuDto(friend);
            var currentIds = dto.QuotesId ?? [];
            var allowedIds = available.Select(q => q.QuoteId).Concat(currentIds).ToHashSet();
            if (SelectedQuoteIds.Any(quoteId => !allowedIds.Contains(quoteId)))
                throw new ArgumentException("A selected quote is no longer available. Please select again.");

            dto.QuotesId = currentIds.Concat(SelectedQuoteIds).Distinct().ToList();
            await friends.UpdateFriendAsync(dto);
            return RedirectToPage(new { id });
        }
        catch (ArgumentException ex) { Error = ex.Message; return await LoadAsync(id); }
    }

    public async Task<IActionResult> OnPostDeletePetAsync(Guid id, Guid petId)
    {
        try
        {
            var friend = (await friends.ReadFriendAsync(id, false)).Item;
            if (friend.Pets?.Any(p => p.PetId == petId) != true) return NotFound();
            await pets.DeletePetAsync(petId);
            return RedirectToPage(new { id });
        }
        catch (ArgumentException ex) { Error = ex.Message; return await LoadAsync(id); }
    }

    public async Task<IActionResult> OnPostDeleteQuoteAsync(Guid id, Guid quoteId)
    {
        try
        {
            var friend = (await friends.ReadFriendAsync(id, false)).Item;
            if (friend.Quotes?.Any(q => q.QuoteId == quoteId) != true) return NotFound();
            var dto = new FriendCuDto(friend);
            dto.QuotesId = dto.QuotesId?.Where(q => q != quoteId).ToList() ?? [];
            await friends.UpdateFriendAsync(dto);
            return RedirectToPage(new { id });
        }
        catch (ArgumentException ex) { Error = ex.Message; return await LoadAsync(id); }
    }
}
