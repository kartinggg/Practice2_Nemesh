

namespace RentalPoint.Models
{
    public class Equipment
    {
        public int Id { get; set; }

        public string InventoryNumber { get; set; } = "";

        public string TypeName { get; set; } = "";

        public string Name { get; set; } = "";

        public decimal DailyPrice { get; set; }

        public string Condition { get; set; } = "";
    }
}
