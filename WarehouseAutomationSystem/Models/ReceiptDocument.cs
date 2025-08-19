using System.ComponentModel.DataAnnotations;

namespace WarehouseAutomationSystem.Models
{
    public class ReceiptDocument
    {
        public int id { get; set; }

        [Required(ErrorMessage = "Не указан номер поступления")]
        [StringLength(10, MinimumLength = 1, ErrorMessage = "Длина строки должна быть от 1 до 10 символов")]
        public string? receiptNumber { get; set; }

        [Required(ErrorMessage = "Не указана дата")]
        public DateTime? date { get; set; }
    }
}
