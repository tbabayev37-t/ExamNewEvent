using System.Threading.Tasks;
using ExamNewEvent.Contexts;
using ExamNewEvent.Helpers;
using ExamNewEvent.Models;
using ExamNewEvent.ViewModels.SpeakerViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExamNewEvent.Areas.Admin.Controllers;
[Area("Admin")]
//[Authorize(Roles ="Admin")]

public class SpeakerController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly string FolderPath;
    public SpeakerController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
        FolderPath = Path.Combine(_environment.WebRootPath, "images");
    }
    public async Task<IActionResult> Index()
    {
        var speaker = await _context.Speakers.Select(opt => new SpekerGetVM()
        {
            Id = opt.Id,
            Fullname = opt.Fullname,
            ImagePath = opt.ImagePath,
            PositionName = opt.Position.Name
        }).ToListAsync();
        return View(speaker);
    }
    public async Task<IActionResult> Create()
    {
        await SendPositionWithViewBag();
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(SpeakerCreateVM vm)
    {
        await SendPositionWithViewBag();
        if (!ModelState.IsValid)
        {
            return View(vm);
        }
        var isposition = await _context.Positions.AnyAsync(x => x.Id == vm.PositionId);
        if (!isposition)
        {
            ModelState.AddModelError("", "This position is not valid");
            return View(vm);
        }
        if (!vm.Image?.CheckSize(2) ?? false)
        {
            ModelState.AddModelError("Image", "Wrong format! Image maximum size must be 2 mb");
            return View(vm);
        }
        if (!vm.Image?.CheckType("image") ?? false)
        {
            ModelState.AddModelError("Image", "Wrong format! File must be only image format");
            return View(vm);
        }
        var uniqueFileName = await vm.Image.UploadFile(FolderPath);
        Speaker speaker = new()
        {
            Fullname = vm.Fullname,
            PositionId = vm.PositionId,
            ImagePath = uniqueFileName

        };
        await _context.Speakers.AddAsync(speaker);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var speaker = await _context.Speakers.FindAsync(id);
        if (speaker is null)
        {
            return NotFound();
        }
        SpeakerUpdateVM vm = new()
        {
            Id = speaker.Id,
            Fullname = speaker.Fullname,
            PositionId = speaker.PositionId
        };
        await SendPositionWithViewBag();
        return View(vm);
    }
    [HttpPost]
    public async Task<IActionResult> Update(SpeakerUpdateVM vm)
    {
        await SendPositionWithViewBag();
        if (!ModelState.IsValid)
        {
            return View(vm);
        }
        var existSpeakers = await _context.Speakers.FindAsync(vm.Id);
        if(existSpeakers is null)
        {
            return NotFound();
        }
        var isExistPosition = await _context.Positions.AnyAsync(x => x.Id == vm.PositionId);
        if (!isExistPosition)
        {
            ModelState.AddModelError("", "This position is not valid");
            return View(vm);
        }
        if (!vm.Image?.CheckSize(2) ?? false)
        {
            ModelState.AddModelError("Image", "Wrong format! Image maximum size must be 2 mb");
            return View(vm);
        }
        if (!vm.Image?.CheckType("image") ?? false)
        {
            ModelState.AddModelError("Image", "Wrong format! File must be only image format");
            return View(vm);
        }
        existSpeakers.Fullname = vm.Fullname;
        existSpeakers.PositionId = vm.PositionId;
        if(vm.Image is { })
        {
            string newFileName = await vm.Image.UploadFile(FolderPath);
            string deletefile = Path.Combine(FolderPath, existSpeakers.ImagePath);
            FileHelper.DeleteFile(deletefile);
            existSpeakers.ImagePath = newFileName;
        }
        _context.Speakers.Update(existSpeakers);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));

    }
    public async Task<IActionResult> Delete(int id)
    {
        var speaker = await _context.Speakers.FindAsync(id);
        if(speaker is null)
        {
            return NotFound();
        }
        _context.Speakers.Remove(speaker);
        await _context.SaveChangesAsync();
        string deletedSpeaker = Path.Combine(FolderPath, speaker.ImagePath);
        FileHelper.DeleteFile(deletedSpeaker);
        return RedirectToAction(nameof(Index));
    }

    public async Task SendPositionWithViewBag()
    {
        var position = await _context.Positions.Select(opt => new SelectListItem { Text = opt.Name, Value = opt.Id.ToString() }).ToListAsync();
        ViewBag.Positions = position;
    }
}
