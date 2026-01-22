using System.ComponentModel.DataAnnotations;

namespace ExamNewEvent.ViewModels.SpeakerViewModel
{
    public class SpeakerCreateVM
    {
        [Required]
        public IFormFile Image { get; set; } = null!;
        [Required,MaxLength(128),MinLength(3)]
        public string Fullname { get; set; } = string.Empty;
        [Required]
        public int PositionId { get; set; }
    }
}
