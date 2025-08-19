using System.ComponentModel.DataAnnotations;

namespace WarehouseAutomationSystem.Models
{
    public class UnitOfMeasure
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Не указана единица измерения")]
        [StringLength(5, MinimumLength = 1, ErrorMessage = "Длина строки должна быть от 1 до 5 символов")]
        public string? Name { get; set; }

        public bool IsActive { get; set; } = false;
    }
}
