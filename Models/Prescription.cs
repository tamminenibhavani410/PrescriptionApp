using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace PrescriptionApp.Models
{
    public class Prescription
    {
        public int PrescriptionId { get; set; }

        [Required(ErrorMessage = "Please enter a MedicationName.")]
        public string MedicationName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a FillStatus.")]
        public string? FillStatus { get; set; }

        [Required(ErrorMessage = "Please enter a Cost.")]
        public string? Cost { get; set; }
        
        [Required(ErrorMessage = "Please enter a RequestTime.")]
        public DateTime? RequestTime { get; set; }
        public string Slug =>
            MedicationName?.Replace(' ', '-').ToLower() + '-' + FillStatus?.ToString();
    }
}
