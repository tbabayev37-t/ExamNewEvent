using System.Diagnostics;
using System.Threading.Tasks;
using ExamNewEvent.Contexts;
using ExamNewEvent.ViewModels.SpeakerViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamNewEvent.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var speakers = await _context.Speakers.Select(opt => new SpekerGetVM()
            {
                Id = opt.Id,
                Fullname = opt.Fullname,
                PositionName = opt.Position.Name,
                ImagePath = opt.ImagePath
            }).ToListAsync();
            return View(speakers);
        }
    }
}
