using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace durjaven.Models
{
    public class RentalRequestItem
    {
        [Required]
        public int RentalRequestId { get; set; }

        [Required]
        public int EquipmentItemId { get; set; }

        [Required(ErrorMessage = "Количеството е задължително.")]
        [Range(1, int.MaxValue, ErrorMessage = "Количеството трябва да е поне 1.")]
        [Display(Name = "Requested Quantity")]
        public int Quantity { get; set; }

        [ForeignKey(nameof(RentalRequestId))]
        public RentalRequest? RentalRequest { get; set; }

        [ForeignKey(nameof(EquipmentItemId))]
        public EquipmentItem? EquipmentItem { get; set; }
    }
}