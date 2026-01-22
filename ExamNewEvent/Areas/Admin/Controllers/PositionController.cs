using System.Threading.Tasks;
using ExamNewEvent.Contexts;
using ExamNewEvent.Models;
using ExamNewEvent.ViewModels.PositionViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamNewEvent.Areas.Admin.Controllers;
[Area("Admin")]
//[Authorize("Admin")]

public class PositionController(AppDbContext _context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var position = await _context.Positions.Select(opt => new PosGetVM()
        {
            Id = opt.Id,
            name = opt.Name
        }).ToListAsync();
        return View(position);
    }
    public IActionResult Create()
    {
       return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(PosCreateVM vm)
    {
        Position position = new()
        {
            Name = vm.name
        };
        await _context.Positions.AddAsync(position);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id)
    {
        var deleteposition = await _context.Positions.FindAsync(id);
        if(deleteposition is null)
        {
            return NotFound();
        }
        _context.Positions.Remove(deleteposition);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Update(int id)
    {
        var position = await _context.Positions.FindAsync(id);
        if(position is null)
        {
            return NotFound();
        }
        PosUpdateVM vm = new()
        {
            Id = position.Id,
            name = position.Name
        };
        return View(vm);
    }
    [HttpPost]
    public async Task<IActionResult> Update(PosUpdateVM vm)
    {
        var existPosition = await _context.Positions.FindAsync(vm.Id);
        if(existPosition is null)
        {
            return NotFound();
        }
        existPosition.Name = vm.name;
        _context.Positions.Update(existPosition);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
