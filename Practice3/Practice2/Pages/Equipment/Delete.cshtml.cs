

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RentalPoint.Data;
using RentalPoint.Models;

namespace RentalPoint.Pages.Equipment
{
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        public RentalPoint.Models.Equipment Equipment { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var equipment = await _context.Equipments
                .Include(e => e.EquipmentType)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipment == null)
                return NotFound();

            Equipment = equipment;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var equipment = await _context.Equipments
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipment == null)
                return NotFound();

            _context.Equipments.Remove(equipment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Спорядження успішно видалено!";

            return RedirectToPage("./Index");
        }
    }
}
