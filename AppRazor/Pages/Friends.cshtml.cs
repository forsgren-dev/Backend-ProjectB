using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages;

public class FriendsModel(IFriendsService friends) : PageModel
{
    public List<IFriend> Items { get; private set; } = [];
    public string Country { get; private set; }
    public string City { get; private set; }
    public string SearchFilter { get; private set; }
    public List<SelectListItem> CountryItems { get; private set; } = [];
    public int PageSize { get; } = 10;
    public int ThisPageNr { get; private set; }
    public int NrOfPages { get; private set; }
    public int PrevPageNr => Math.Max(0, ThisPageNr - 1);
    public int NextPageNr => Math.Min(NrOfPages - 1, ThisPageNr + 1);
    public int FirstVisiblePage => (ThisPageNr / 10) * 10;
    public int NrVisiblePages => Math.Min(10, NrOfPages - FirstVisiblePage);
    public int Total { get; private set; }
    public async Task<IActionResult> OnGetAsync(string country, string city, string search, int pagenr = 0)
    {
        country = string.IsNullOrWhiteSpace(country) ? null : country;
        city = string.IsNullOrWhiteSpace(city) ? null : city;
        if (city != null && country == null) return BadRequest();
        Country = country;
        City = city;
        SearchFilter = search?.Trim();
        CountryItems = (await friends.ReadCountriesAsync())
            .Select(item => new SelectListItem { Value = item.Country, Text = item.Country }).ToList();
        ThisPageNr = Math.Max(0, pagenr);
        var result = await friends.ReadFriendsByLocationAsync(country, city, SearchFilter, ThisPageNr, PageSize);
        NrOfPages = result.PageCount;
        if (NrOfPages > 0 && ThisPageNr >= NrOfPages)
        {
            ThisPageNr = NrOfPages - 1;
            result = await friends.ReadFriendsByLocationAsync(country, city, SearchFilter, ThisPageNr, PageSize);
        }
        Items = result.PageItems;
        Total = result.DbItemsCount;
        return Page();
    }
}
