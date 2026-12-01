using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Interfaces;

namespace AppRazor.Pages;

public class CountriesModel(IFriendsService friends) : PageModel
{
    public List<(string Country, int Friends)> Countries { get; private set; } = [];
    public int PageSize { get; } = 10;
    public int ThisPageNr { get; private set; }
    public int NrOfPages { get; private set; }
    public int PrevPageNr => Math.Max(0, ThisPageNr - 1);
    public int NextPageNr => Math.Min(NrOfPages - 1, ThisPageNr + 1);
    public int FirstVisiblePage => (ThisPageNr / 10) * 10;
    public int NrVisiblePages => Math.Min(10, NrOfPages - FirstVisiblePage);

    public async Task OnGetAsync(int pagenr = 0)
    {
        var all = await friends.ReadCountriesAsync();
        NrOfPages = (int)Math.Ceiling((double)all.Count / PageSize);
        ThisPageNr = Math.Clamp(pagenr, 0, Math.Max(0, NrOfPages - 1));
        Countries = all.Skip(ThisPageNr * PageSize).Take(PageSize).ToList();
    }
}
