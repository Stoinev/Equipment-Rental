using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace durjaven.Models
{
    public class EquipmentItem
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Името е задължително.")]
        [MaxLength(64, ErrorMessage = "Името не може да надвишава 64 символа.")]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(255, ErrorMessage = "Описанието не може да надвишава 255 символа.")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Количеството е задължително.")]
        [Range(0, int.MaxValue, ErrorMessage = "Количеството не може да е отрицателно.")]
        [Display(Name = "Available Quantity")]
        public int AvailableQuantity { get; set; }

        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        [Required]
        [Display(Name = "Condition")]
        public EquipmentCondition Condition { get; set; } = EquipmentCondition.New;
        public ICollection<RentalRequestItem> RentalRequestItems { get; set; } = new List<RentalRequestItem>();
        public enum EquipmentCondition
        {
            New = 0,
            Used = 1,
            NeedsRepair = 2
        }
    }
}