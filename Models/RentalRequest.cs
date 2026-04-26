using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using durjaven.Areas.Identity.Data;

namespace durjaven.Models
{
    public class RentalRequest
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Началната дата е задължителна.")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Крайната дата е задължителна.")]
        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [MaxLength(500)]
        [Display(Name = "Comment / Purpose")]
        public string? Comment { get; set; }

        [Required]
        [Display(Name = "Status")]
        public RentalStatus Status { get; set; } = RentalStatus.Pending;

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public siteUser? User { get; set; }
        public ICollection<RentalRequestItem> RentalRequestItems { get; set; } = new List<RentalRequestItem>();

        public enum RentalStatus
        {
            Pending = 0,
            Approved = 1,
            Rejected = 2
        }
    }
}