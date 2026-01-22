using System.Threading.Tasks;
using ExamNewEvent.Models;
using ExamNewEvent.ViewModels.UserViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExamNewEvent.Controllers
{
    public class AccountController(UserManager<AppUser> _userManager,SignInManager<AppUser>_signInManager,RoleManager<IdentityRole>_roleManager) : Controller
    {
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            AppUser user = new()
            {
                Fullname=vm.Fullname,
                Email=vm.Email,
                UserName=vm.Username
            };
            var passwordUser = await _userManager.CreateAsync(user, vm.Password);
            if(!passwordUser.Succeeded)
            {
                foreach (var error in passwordUser.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(vm);
            }
            await _userManager.AddToRoleAsync(user, "Member");
            await _signInManager.SignInAsync(user, false);
            return RedirectToAction("Index", "Home");
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var emailUser = await _userManager.FindByEmailAsync(vm.Email);
            if(emailUser is null)
            {
                ModelState.AddModelError("", "Email or password is wrong");
                return View(vm);
            }
            var passwordUser = await _signInManager.PasswordSignInAsync(emailUser, vm.Password, false, true);
            if (!passwordUser.Succeeded)
            {
                ModelState.AddModelError("", "Email or password is wrong");
                return View(vm);
            }
            return RedirectToAction("Index", "Home");
        }
        public async Task<IActionResult> LogOut()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> CreateRoles()
        {
            await _roleManager.CreateAsync(new() { Name = "Admin" });
            await _roleManager.CreateAsync(new() { Name = "Member" });
            await _roleManager.CreateAsync(new() { Name = "Moderator" });
            return Ok("Roles was created");
        }
    }
}
