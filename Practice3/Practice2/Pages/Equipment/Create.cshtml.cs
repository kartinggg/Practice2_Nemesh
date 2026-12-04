
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EquipmentModel = RentalPoint.Models.Equipment;

namespace RentalPoint.Pages.Equipment
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public EquipmentModel Equipment { get; set; } = new();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (Equipment.DailyPrice <= 0)
            {
                ModelState.AddModelError(
                    "Equipment.DailyPrice",
                    "Ціна за день повинна бути більшою за 0."
                );
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            RentalPoint.Models.EquipmentStore.Add(Equipment);

            TempData["SuccessMessage"] = "Спорядження успішно додано!";

            return RedirectToPage("Index");
        }
    }
}