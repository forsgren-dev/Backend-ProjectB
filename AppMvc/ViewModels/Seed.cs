using System.ComponentModel.DataAnnotations;

namespace AppMvc.ViewModels;

public class Seed
{
    public int NrOfFriends { get; set; }
    [Required(ErrorMessage = "You must enter a number of items to seed")]
    [Range(1, 100000)]
    public int NrOfItemsToSeed { get; set; } = 100;
    public bool RemoveSeeds { get; set; } = true;
}
