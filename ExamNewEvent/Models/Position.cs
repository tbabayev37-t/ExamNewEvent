using ExamNewEvent.Models.Common;

namespace ExamNewEvent.Models
{
    public class Position:BaseEntity
    {
        public string Name { get; set; } = null!;
        public ICollection<Speaker> Speakers { get; set; } = [];
    }
}
