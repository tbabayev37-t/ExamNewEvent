using System.ComponentModel.DataAnnotations;
using ExamNewEvent.Models.Common;

namespace ExamNewEvent.ViewModels.SpeakerViewModel
{
    public class SpeakerUpdateVM:BaseEntity
    {
        [Required]
        public IFormFile? Image { get; set; }
        [Required, MaxLength(128), MinLength(3)]
        public string Fullname { get; set; } = string.Empty;
        [Required]
        public int PositionId { get; set; }
    }
}
