using Microsoft.AspNetCore.Identity;

namespace ExamNewEvent.Models
{
    public class AppUser:IdentityUser
    {
        public string Fullname { get; set; } = string.Empty;
    }
}
