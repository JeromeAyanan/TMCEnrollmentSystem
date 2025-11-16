using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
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

        public List<Section>? AvailableSections { get; set; } // This should be AvailableSections
    }
}