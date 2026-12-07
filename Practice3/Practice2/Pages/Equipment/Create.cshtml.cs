
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;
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
            if (RentalPoint.Models.EquipmentStore.GetAll()
                .Any(e => e.InventoryNumber == Equipment.InventoryNumber))
            {
                ModelState.AddModelError(
                    "Equipment.InventoryNumber",
                    "Спорядження з таким інвентарним номером уже існує."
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