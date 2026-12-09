
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentalPoint.Data;
using RentalPoint.Models;
using EquipmentModel = RentalPoint.Models.Equipment;

namespace RentalPoint.Pages.Equipment
{
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public EquipmentModel Equipment { get; set; } = new();

        public SelectList EquipmentTypeOptions { get; set; } = default!;

        private async Task LoadEquipmentTypesAsync()
        {
            EquipmentTypeOptions = new SelectList(
                await _context.EquipmentTypes
                    .OrderBy(t => t.Name)
                    .ToListAsync(),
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
            bool duplicate = await _context.Equipments
                .AnyAsync(e =>
                    e.InventoryNumber == Equipment.InventoryNumber);

            if (duplicate)
            {
                ModelState.AddModelError(
                    "Equipment.InventoryNumber",
                    "Спорядження з таким інвентарним номером уже існує.");
            }

            if (!ModelState.IsValid)
            {
                await LoadEquipmentTypesAsync();
                return Page();
            }

            _context.Equipments.Add(Equipment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Спорядження успішно додано!";

            return RedirectToPage("Index");
        }
    }
}
