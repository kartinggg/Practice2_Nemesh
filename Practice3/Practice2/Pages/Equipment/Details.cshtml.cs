
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RentalPoint.Services;
using EquipmentModel = RentalPoint.Models.Equipment;

namespace RentalPoint.Pages.Equipment
{
    public class DetailsModel : PageModel
    {
        private readonly IEquipmentService _equipmentService;

        public DetailsModel(IEquipmentService equipmentService)
        {
            _equipmentService = equipmentService;
        }

        public EquipmentModel? Equipment { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Equipment = await _equipmentService.GetByIdAsync(id);

            if (Equipment == null)
                return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostRepairAsync(int id)
        {
            var equipment = await _equipmentService.GetByIdAsync(id);

            if (equipment == null)
                return NotFound();

            equipment.Condition = "Ремонт";

            bool updated = await _equipmentService.UpdateAsync(equipment);

            if (!updated)
                return NotFound();

            TempData["SuccessMessage"] =
                "Стан спорядження змінено на «Ремонт».";

            return RedirectToPage(new { id });
        }
    }
}
