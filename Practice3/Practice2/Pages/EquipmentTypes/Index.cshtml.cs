

using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RentalPoint.Data;
using RentalPoint.Models;

namespace RentalPoint.Pages.EquipmentTypes
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<EquipmentType> EquipmentTypes { get; set; } = new();

        public async Task OnGetAsync()
        {
            EquipmentTypes = await _context.EquipmentTypes
                .Include(t => t.Equipments)
                .OrderBy(t => t.Name)
                .ToListAsync();
        }
    }
}
