
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RentalPoint.Services;
using EquipmentModel = RentalPoint.Models.Equipment;

namespace RentalPoint.Pages.Equipment
{
    public class DeleteModel : PageModel
    {
        private readonly IEquipmentService _equipmentService;

        public DeleteModel(IEquipmentService equipmentService)
        {
            _equipmentService = equipmentService;
        }

        public EquipmentModel Equipment { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var equipment = await _equipmentService.GetByIdAsync(id.Value);

            if (equipment == null)
                return NotFound();

            Equipment = equipment;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            bool deleted = await _equipmentService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            TempData["SuccessMessage"] = "Спорядження успішно видалено!";

            return RedirectToPage("./Index");
        }
    }
}
