using _1921050639_BaiThiMoi.Data;
using _1921050639_BaiThiMoi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _1921050639_BaiThiMoi.Controllers;

public class AccountController(
    AppDbContext db,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : Controller
{
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        var result = await signInManager.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            return Url.IsLocalUrl(returnUrl)
                ? Redirect(returnUrl!)
                : RedirectToAction("Index", "KetQuaThi");
        }

        ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
        ViewData["ReturnUrl"] = returnUrl;
        return View(model);
    }

    [AllowAnonymous]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
    {
        var student = await db.SinhViens.FirstOrDefaultAsync(
            item => item.MaSinhVien == model.StudentCode.Trim(), cancellationToken);
        if (student is null)
        {
            ModelState.AddModelError(nameof(model.StudentCode), "Mã sinh viên chưa có trong hệ thống.");
        }
        else if (await userManager.Users.AnyAsync(user => user.SinhVienId == student.SinhVienId, cancellationToken))
        {
            ModelState.AddModelError(nameof(model.StudentCode), "Mã sinh viên đã liên kết với tài khoản khác.");
        }

        if (!ModelState.IsValid || student is null)
        {
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            SinhVienId = student.SinhVienId
        };
        var created = await userManager.CreateAsync(user, model.Password);
        if (!created.Succeeded)
        {
            AddErrors(created);
            return View(model);
        }

        var assigned = await userManager.AddToRoleAsync(user, "Student");
        if (!assigned.Succeeded)
        {
            await userManager.DeleteAsync(user);
            AddErrors(assigned);
            return View(model);
        }

        await signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "KetQuaThi");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ManageRoles(CancellationToken cancellationToken)
    {
        var users = await userManager.Users.OrderBy(user => user.Email).ToListAsync(cancellationToken);
        var model = new List<UserRoleViewModel>();
        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            model.Add(new UserRoleViewModel
            {
                UserId = user.Id,
                Email = user.Email ?? user.UserName ?? string.Empty,
                CurrentRoles = string.Join(", ", roles),
                Role = roles.FirstOrDefault() ?? "Student"
            });
        }

        return View(model);
    }

    [HttpPost, Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetRole(int userId, string role)
    {
        if (!new[] { "Admin", "Staff", "Student" }.Contains(role))
        {
            TempData["Error"] = "Role không hợp lệ.";
            return RedirectToAction(nameof(ManageRoles));
        }

        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return NotFound();
        }

        var currentRoles = await userManager.GetRolesAsync(user);
        if (currentRoles.Contains("Admin") && role != "Admin")
        {
            var admins = await userManager.GetUsersInRoleAsync("Admin");
            if (admins.Count <= 1 || userManager.GetUserId(User) == user.Id.ToString())
            {
                TempData["Error"] = "Không thể gỡ Admin cuối cùng hoặc tự khóa tài khoản hiện tại.";
                return RedirectToAction(nameof(ManageRoles));
            }
        }

        if (!currentRoles.Contains(role))
        {
            var added = await userManager.AddToRoleAsync(user, role);
            if (!added.Succeeded)
            {
                AddErrors(added);
                TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(value => value.Errors).Select(error => error.ErrorMessage));
                return RedirectToAction(nameof(ManageRoles));
            }
        }

        var removed = currentRoles.Where(current => current != role).ToArray();
        if (removed.Length > 0)
        {
            await userManager.RemoveFromRolesAsync(user, removed);
        }

        TempData["Message"] = "Đã cập nhật role.";
        return RedirectToAction(nameof(ManageRoles));
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    private void AddErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }
}