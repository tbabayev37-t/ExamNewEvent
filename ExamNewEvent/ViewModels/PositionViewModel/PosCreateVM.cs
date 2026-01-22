using System.ComponentModel.DataAnnotations;

namespace ExamNewEvent.ViewModels.PositionViewModel
{
    public class PosCreateVM
    {
        [Required]
        public string name { get; set; }
    }
}
