using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Interfaces;

namespace AppRazor.Pages;

public class CitiesModel(IFriendsService friends) : PageModel
{
    public string Country { get; private set; }
    public List<(string City, int Friends, int Pets)> Cities { get; private set; } = [];
    public int PageSize { get; } = 10;
    public int ThisPageNr { get; private set; }
    public int NrOfPages { get; private set; }
    public int PrevPageNr => Math.Max(0, ThisPageNr - 1);
    public int NextPageNr => Math.Min(NrOfPages - 1, ThisPageNr + 1);
    public int FirstVisiblePage => (ThisPageNr / 10) * 10;
    public int NrVisiblePages => Math.Min(10, NrOfPages - FirstVisiblePage);
    public async Task<IActionResult> OnGetAsync(string country, int pagenr = 0)
    {
        if (string.IsNullOrWhiteSpace(country)) return RedirectToPage("/Countries");
        Country = country;
        var all = await friends.ReadCitiesAsync(country);
        NrOfPages = (int)Math.Ceiling((double)all.Count / PageSize);
        ThisPageNr = Math.Clamp(pagenr, 0, Math.Max(0, NrOfPages - 1));
        Cities = all.Skip(ThisPageNr * PageSize).Take(PageSize).ToList();
        return Page();
    }
}
