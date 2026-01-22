using ExamNewEvent.Models.Common;

namespace ExamNewEvent.Models
{
    public class Speaker:BaseEntity
    {
        public string ImagePath { get; set; } = string.Empty;
        public string Fullname { get; set; } = string.Empty;
        public int PositionId { get; set; }
        public Position? Position { get; set; }
    }
}
