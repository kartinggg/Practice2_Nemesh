
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RentalPoint.Services;
using EquipmentModel = RentalPoint.Models.Equipment;

namespace RentalPoint.Pages.Equipment
{
    public class CreateModel : PageModel
    {
        private readonly IEquipmentService _equipmentService;

        public CreateModel(IEquipmentService equipmentService)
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

        public async Task OnGetAsync()
        {
            await LoadEquipmentTypesAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadEquipmentTypesAsync();
                return Page();
            }

            bool added = await _equipmentService.AddAsync(Equipment);

            if (!added)
            {
                ModelState.AddModelError(
                    "Equipment.InventoryNumber",
                    "Спорядження з таким інвентарним номером уже існує.");

                await LoadEquipmentTypesAsync();
                return Page();
            }

            TempData["SuccessMessage"] = "Спорядження успішно додано!";

            return RedirectToPage("Index");
        }
    }
}
