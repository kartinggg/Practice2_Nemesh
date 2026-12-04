
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RentalPoint.Pages.EquipmentTypes.Info;

public class IndexModel : PageModel
{
    public string? Type { get; set; }

    public void OnGet(string? type)
    {
        Type = type;
    }
}