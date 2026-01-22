using ExamNewEvent.Models.Common;

namespace ExamNewEvent.ViewModels.SpeakerViewModel
{
    public class SpekerGetVM:BaseEntity
    {
        public string ImagePath { get; set; } = string.Empty;
        public string Fullname { get; set; } = string.Empty;
        public string PositionName { get; set; } = string.Empty;
    }
}
