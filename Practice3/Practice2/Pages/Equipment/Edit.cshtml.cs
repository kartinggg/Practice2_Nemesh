
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RentalPoint.Services;
using EquipmentModel = RentalPoint.Models.Equipment;

namespace RentalPoint.Pages.Equipment
{
    public class EditModel : PageModel
    {
        private readonly IEquipmentService _equipmentService;

        public EditModel(IEquipmentService equipmentService)
        {
            _equipmentService = equipmentService;
        }

        [BindProperty]
        public EquipmentModel Equipment { get; set; } = new();

        public SelectList EquipmentTypeOptions { get; set; } = default!;

        private async Task LoadEquipmentTypesAsync()
        {
            var types = await _equipmentService.GetEquipmentTypesAsync();

            EquipmentTypeOptions = new SelectList(
                types,
                "Id",
                "Name",
                Equipment.EquipmentTypeId);
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var equipment = await _equipmentService.GetByIdAsync(id.Value);

            if (equipment == null)
                return NotFound();

            Equipment = equipment;

            await LoadEquipmentTypesAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadEquipmentTypesAsync();
                return Page();
            }

            bool updated = await _equipmentService.UpdateAsync(Equipment);

            if (!updated)
            {
                ModelState.AddModelError(
                    "Equipment.InventoryNumber",
                    "Спорядження не знайдено або такий інвентарний номер уже існує.");

                await LoadEquipmentTypesAsync();
                return Page();
            }

            TempData["SuccessMessage"] = "Спорядження успішно відредаговано!";

            return RedirectToPage("./Index");
        }
    }
}
