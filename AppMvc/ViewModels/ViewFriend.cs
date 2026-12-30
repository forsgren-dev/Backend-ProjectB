using Models.Interfaces;

namespace AppMvc.ViewModels;

public class ViewFriend
{
    public IFriend Friend { get; set; }
    public string Error { get; set; }
    public List<IQuote> AvailableQuotes { get; set; } = [];
    public List<Guid> SelectedQuoteIds { get; set; } = [];
}
