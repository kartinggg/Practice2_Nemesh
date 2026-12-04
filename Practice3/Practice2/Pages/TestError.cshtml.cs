
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RentalPoint.Pages;

public class TestErrorModel : PageModel
{
    public void OnGet()
    {
        throw new Exception("Тест");
    }
}