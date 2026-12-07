using System.ComponentModel.DataAnnotations;

namespace RentalPoint.Models
{
    public class EquipmentType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Назва типу")]
        public string Name { get; set; } = "";

        [Display(Name = "Застава")]
        public decimal Deposit { get; set; }

        public ICollection<Equipment> Equipments { get; set; }
            = new List<Equipment>();
    }
}