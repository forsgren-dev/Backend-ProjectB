using Models.Interfaces;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppMvc.ViewModels;

public class ListOfFriends
{
    public List<IFriend> Items { get; set; } = [];
    public string Country { get; set; }
    public string City { get; set; }
    public string SearchFilter { get; set; }
    public List<SelectListItem> CountryItems { get; set; } = [];
    public int Total { get; set; }
    public int PageSize { get; } = 10;
    public int ThisPageNr { get; set; }
    public int NrOfPages { get; private set; }
    public int PrevPageNr => Math.Max(0, ThisPageNr - 1);
    public int NextPageNr => Math.Min(NrOfPages - 1, ThisPageNr + 1);
    public int FirstVisiblePage => (ThisPageNr / 10) * 10;
    public int NrVisiblePages => Math.Min(10, NrOfPages - FirstVisiblePage);

    public void UpdatePagination(int count)
    {
        NrOfPages = (int)Math.Ceiling((double)count / PageSize);
        ThisPageNr = Math.Clamp(ThisPageNr, 0, Math.Max(0, NrOfPages - 1));
    }
}
