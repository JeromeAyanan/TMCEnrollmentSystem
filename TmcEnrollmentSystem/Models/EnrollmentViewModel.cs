using System.ComponentModel.DataAnnotations;
using TMCEnrollmentSystem.Models;

namespace TMCEnrollmentSystem.ViewModels
{
    public class EnrollmentViewModel
    {
        [Required(ErrorMessage = "Please select a section")]
        [Display(Name = "Select Section")]
        public int SectionId { get; set; }

        [Display(Name = "Upload Documents")]
        public List<IFormFile>? Documents { get; set; }

        public List<Section>? Sections { get; set; }
    }
}