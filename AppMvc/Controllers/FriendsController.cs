using AppMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Models.DTO;
using Services.Interfaces;

namespace AppMvc.Controllers;

public class FriendsController(
    IFriendsService friends,
    IAddressesService addresses,
    IPetsService pets,
    IQuotesService quotes) : Controller
{
    public async Task<IActionResult> Countries(int pagenr = 0)
    {
        var all = await friends.ReadCountriesAsync();
        var vm = new Countries { ThisPageNr = pagenr };
        vm.UpdatePagination(all.Count);
        vm.Items = all.Skip(vm.ThisPageNr * vm.PageSize).Take(vm.PageSize).ToList();
        return View(vm);
    }

    public async Task<IActionResult> Cities(string country, int pagenr = 0)
    {
        if (string.IsNullOrWhiteSpace(country)) return RedirectToAction(nameof(Countries));
        var all = await friends.ReadCitiesAsync(country);
        var vm = new Cities { Country = country, ThisPageNr = pagenr };
        vm.UpdatePagination(all.Count);
        vm.Items = all.Skip(vm.ThisPageNr * vm.PageSize).Take(vm.PageSize).ToList();
        return View(vm);
    }

    public async Task<IActionResult> ListOfFriends(string country, string city, string search, int pagenr = 0)
    {
        country = string.IsNullOrWhiteSpace(country) ? null : country;
        city = string.IsNullOrWhiteSpace(city) ? null : city;
        if (city != null && country == null) return BadRequest();
        var vm = new ListOfFriends { Country = country, City = city, SearchFilter = search?.Trim(), ThisPageNr = pagenr };
        await LoadCountryItemsAsync(vm);
        var requestedPage = Math.Max(0, pagenr);
        var result = await friends.ReadFriendsByLocationAsync(country, city, vm.SearchFilter, requestedPage, vm.PageSize);
        vm.UpdatePagination(result.DbItemsCount);
        if (vm.ThisPageNr != requestedPage)
            result = await friends.ReadFriendsByLocationAsync(country, city, vm.SearchFilter, vm.ThisPageNr, vm.PageSize);
        vm.Items = result.PageItems;
        vm.Total = result.DbItemsCount;
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SearchFriend(ListOfFriends vm)
    {
        vm.Country = string.IsNullOrWhiteSpace(vm.Country) ? null : vm.Country;
        vm.City = string.IsNullOrWhiteSpace(vm.City) ? null : vm.City;
        if (vm.City != null && vm.Country == null) return BadRequest();
        vm.SearchFilter = vm.SearchFilter?.Trim();
        await LoadCountryItemsAsync(vm);
        vm.ThisPageNr = 0;
        var result = await friends.ReadFriendsByLocationAsync(vm.Country, vm.City, vm.SearchFilter, vm.ThisPageNr, vm.PageSize);
        vm.Items = result.PageItems;
        vm.Total = result.DbItemsCount;
        vm.UpdatePagination(result.DbItemsCount);
        return View("ListOfFriends", vm);
    }

    private async Task LoadCountryItemsAsync(ListOfFriends vm)
    {
        vm.CountryItems = (await friends.ReadCountriesAsync())
            .Select(item => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
            {
                Value = item.Country,
                Text = item.Country
            }).ToList();
    }

    public async Task<IActionResult> ViewFriend(Guid id)
    {
        try
        {
            return View(new ViewFriend
            {
                Friend = (await friends.ReadFriendAsync(id, false)).Item,
                AvailableQuotes = await quotes.ReadAvailableQuotesAsync(id)
            });
        }
        catch (ArgumentException) { return NotFound(); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddQuotes(Guid id, List<Guid> selectedQuoteIds)
    {
        try
        {
            var friend = (await friends.ReadFriendAsync(id, false)).Item;
            if (!ModelState.IsValid || selectedQuoteIds == null || selectedQuoteIds.Count == 0)
                throw new ArgumentException("Select at least one quote to add.");

            var available = await quotes.ReadAvailableQuotesAsync(id);
            var dto = new FriendCuDto(friend);
            var currentIds = dto.QuotesId ?? [];
            var allowedIds = available.Select(q => q.QuoteId).Concat(currentIds).ToHashSet();
            if (selectedQuoteIds.Any(quoteId => !allowedIds.Contains(quoteId)))
                throw new ArgumentException("A selected quote is no longer available. Please select again.");

            dto.QuotesId = currentIds.Concat(selectedQuoteIds).Distinct().ToList();
            await friends.UpdateFriendAsync(dto);
            return RedirectToAction(nameof(ViewFriend), new { id });
        }
        catch (ArgumentException ex) { return await ShowFriendErrorAsync(id, ex.Message, selectedQuoteIds); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePet(Guid id, Guid petId)
    {
        try
        {
            var friend = (await friends.ReadFriendAsync(id, false)).Item;
            if (friend.Pets?.Any(p => p.PetId == petId) != true) return NotFound();
            await pets.DeletePetAsync(petId);
            return RedirectToAction(nameof(ViewFriend), new { id });
        }
        catch (ArgumentException ex) { return await ShowFriendErrorAsync(id, ex.Message); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteQuote(Guid id, Guid quoteId)
    {
        try
        {
            var friend = (await friends.ReadFriendAsync(id, false)).Item;
            if (friend.Quotes?.Any(q => q.QuoteId == quoteId) != true) return NotFound();
            var dto = new FriendCuDto(friend);
            dto.QuotesId = dto.QuotesId?.Where(q => q != quoteId).ToList() ?? [];
            await friends.UpdateFriendAsync(dto);
            return RedirectToAction(nameof(ViewFriend), new { id });
        }
        catch (ArgumentException ex) { return await ShowFriendErrorAsync(id, ex.Message); }
    }

    [HttpGet]
    public async Task<IActionResult> EditFriend(Guid id)
    {
        try
        {
            var friend = (await friends.ReadFriendAsync(id, false)).Item;
            return View(new EditFriend
            {
                FriendId = id,
                FriendInput = new EditFriend.FriendIM { FirstName = friend.FirstName, LastName = friend.LastName,
                    Email = friend.Email, Birthday = friend.Birthday }
            });
        }
        catch (ArgumentException) { return NotFound(); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditFriend(Guid id, EditFriend vm)
    {
        vm.FriendId = id;
        if (!ModelState.IsValid) return View(vm);
        try
        {
            var friend = (await friends.ReadFriendAsync(id, false)).Item;
            var dto = new FriendCuDto(friend) { FirstName = vm.FriendInput.FirstName.Trim(),
                LastName = vm.FriendInput.LastName.Trim(), Email = vm.FriendInput.Email.Trim(), Birthday = vm.FriendInput.Birthday };
            dto.EnsureValidity();
            await friends.UpdateFriendAsync(dto);
            return RedirectToAction(nameof(ViewFriend), new { id });
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
    }

    [HttpGet]
    public async Task<IActionResult> EditAddress(Guid id)
    {
        try
        {
            var friend = (await friends.ReadFriendAsync(id, false)).Item;
            return View(new EditAddress
            {
                FriendId = id,
                AddressInput = friend.Address == null ? new EditAddress.AddressIM() : new EditAddress.AddressIM { StreetAddress = friend.Address.StreetAddress,
                    ZipCode = friend.Address.ZipCode, City = friend.Address.City, Country = friend.Address.Country }
            });
        }
        catch (ArgumentException) { return NotFound(); }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAddress(Guid id, EditAddress vm)
    {
        vm.FriendId = id;
        if (!ModelState.IsValid) return View(vm);
        try
        {
            var friend = (await friends.ReadFriendAsync(id, false)).Item;
            var dto = new AddressCuDto
            {
                StreetAddress = vm.AddressInput.StreetAddress.Trim(), ZipCode = vm.AddressInput.ZipCode,
                City = vm.AddressInput.City.Trim(), Country = vm.AddressInput.Country.Trim(), FriendsId = [id]
            };
            dto.EnsureValidity();
            if (friend.Address != null && friend.Address.StreetAddress == dto.StreetAddress && friend.Address.ZipCode == dto.ZipCode &&
                friend.Address.City == dto.City && friend.Address.Country == dto.Country)
                return RedirectToAction(nameof(ViewFriend), new { id });

            var existingAddressId = await addresses.FindAddressIdAsync(dto);
            if (existingAddressId.HasValue)
                await friends.UpdateFriendAsync(new FriendCuDto(friend) { AddressId = existingAddressId.Value });
            else
                await addresses.CreateAddressAsync(dto);
            return RedirectToAction(nameof(ViewFriend), new { id });
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(vm);
        }
    }

    private async Task<IActionResult> ShowFriendErrorAsync(Guid id, string message, List<Guid> selectedQuoteIds = null)
    {
        try
        {
            var friend = (await friends.ReadFriendAsync(id, false)).Item;
            return View("ViewFriend", new ViewFriend
            {
                Friend = friend, Error = message,
                AvailableQuotes = await quotes.ReadAvailableQuotesAsync(id),
                SelectedQuoteIds = selectedQuoteIds ?? []
            });
        }
        catch (ArgumentException) { return NotFound(); }
    }
}
