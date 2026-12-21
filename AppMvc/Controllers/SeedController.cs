using AppMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace AppMvc.Controllers;

public class SeedController(IAdminService admin) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Seed()
        => View(new Seed { NrOfFriends = await CountFriendsAsync() });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Seed(Seed vm)
    {
        if (!ModelState.IsValid)
        {
            vm.NrOfFriends = await CountFriendsAsync();
            return View(vm);
        }

        if (vm.RemoveSeeds)
        {
            await admin.RemoveSeedAsync(true);
            await admin.RemoveSeedAsync(false);
        }
        await admin.SeedAsync(vm.NrOfItemsToSeed);
        return RedirectToAction("Index", "Home");
    }

    private async Task<int> CountFriendsAsync()
    {
        var info = (await admin.GuestInfoAsync()).Item.Db;
        return info.NrSeededFriends + info.NrUnseededFriends;
    }
}
