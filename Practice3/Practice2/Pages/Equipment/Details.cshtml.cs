
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EquipmentModel = RentalPoint.Models.Equipment;

namespace RentalPoint.Pages.Equipment
{
    public class DetailsModel : PageModel
    {
        public EquipmentModel? Equipment { get; set; }

        public IActionResult OnGet(int id)
        {
            Equipment = RentalPoint.Models.EquipmentStore.Find(id);

            if (Equipment == null)
                return NotFound();

            return Page();
        }

        public IActionResult OnPostRepair(int id)
        {
            var equipment = RentalPoint.Models.EquipmentStore.Find(id);

            if (equipment == null)
                return NotFound();

            equipment.Condition = "Ремонт";

            TempData["SuccessMessage"] = "Стан спорядження змінено на «Ремонт».";

            return RedirectToPage(new { id });
        }
    }
}