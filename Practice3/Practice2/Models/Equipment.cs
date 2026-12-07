
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentalPoint.Models
{
    public class Equipment
    {
        public int Id { get; set; }

        [Display(Name = "Інвентарний номер")]
        [Required(ErrorMessage = "Введіть інвентарний номер.")]
        [RegularExpression(@"^INV-\d{5}$",
            ErrorMessage = "Формат номера: INV-00000.")]
        public string InventoryNumber { get; set; } = "";

        [Display(Name = "Назва спорядження")]
        [Required(ErrorMessage = "Введіть назву спорядження.")]
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Назва повинна містити від {2} до {1} символів.")]
        public string Name { get; set; } = "";

        [Display(Name = "Ціна за день")]
        [Range(typeof(decimal), "10", "5000",
            ErrorMessage = "Ціна повинна бути від 10 до 5000.")]
        public decimal DailyPrice { get; set; }

        [Display(Name = "Стан спорядження")]
        [Required(ErrorMessage = "Оберіть стан спорядження.")]
        public string Condition { get; set; } = "";

        [Display(Name = "Тип спорядження")]
        public int EquipmentTypeId { get; set; }

        public EquipmentType? EquipmentType { get; set; }

        [NotMapped]
        public string TypeName { get; set; } = "";
    }
}