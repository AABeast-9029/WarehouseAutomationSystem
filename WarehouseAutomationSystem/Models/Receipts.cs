using System.ComponentModel.DataAnnotations;

namespace WarehouseAutomationSystem.Models
{
    public class Receipts
    {
        public int id {  get; set; }

        [Required(ErrorMessage = "Не указан документ поступления")]
        public int ReceiptDocumentId { get; set; }
        public ReceiptDocument? ReceiptDocument { get; set; }

        public int ResourceId { get; set; }
        public Resources? Resource {  get; set; }

        public int UnitOfMeasureId { get; set; }
        public UnitOfMeasure? UnitOfMeasure { get; set; }

        [Required(ErrorMessage = "Не указано количество")]
        public int count { get; set; }
    }
}
