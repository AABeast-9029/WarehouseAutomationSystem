using System.ComponentModel.DataAnnotations;

namespace WarehouseAutomationSystem.Models
{
    public class Resources
    {
        public int Id { get; set; } 

        [Required(ErrorMessage = "Не указано имя")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Длина строки должна быть от 3 до 30 символов")]
        public string? Name { get; set; }

        public bool IsActive { get; set; } = false;
    }
}
