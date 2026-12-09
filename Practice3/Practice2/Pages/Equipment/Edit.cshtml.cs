

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentalPoint.Data;
using RentalPoint.Models;
namespace RentalPoint.Pages.Equipment
{
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public RentalPoint.Models.Equipment Equipment { get; set; } = new();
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

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var equipment = await _context.Equipments
                .FirstOrDefaultAsync(e => e.Id == id);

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

            var equipmentToUpdate = await _context.Equipments
                .FirstOrDefaultAsync(e => e.Id == Equipment.Id);

            if (equipmentToUpdate == null)
                return NotFound();

            equipmentToUpdate.InventoryNumber = Equipment.InventoryNumber;
            equipmentToUpdate.Name = Equipment.Name;
            equipmentToUpdate.DailyPrice = Equipment.DailyPrice;
            equipmentToUpdate.Condition = Equipment.Condition;
            equipmentToUpdate.EquipmentTypeId = Equipment.EquipmentTypeId;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Спорядження успішно відредаговано!";

            return RedirectToPage("./Index");
        }
    }
}
