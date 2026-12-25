using _1921050639_BaiThiMoi.Data;
using _1921050639_BaiThiMoi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace _1921050639_BaiThiMoi.Controllers;

[Authorize]
public class KetQuaThiController(
    AppDbContext db,
    IConfiguration configuration,
    UserManager<ApplicationUser> userManager) : Controller
{
    private decimal GetThreshold(LoaiChungChi type)
    {
        var fallback = type switch
        {
            LoaiChungChi.TOEIC => 600m,
            LoaiChungChi.IELTS => 5m,
            _ => 4m
        };

        return configuration.GetValue($"OutputStandards:{type}", fallback);
    }

    public async Task<IActionResult> Index(
        string? search,
        string? loai,
        string? trangThai,
        CancellationToken cancellationToken)
    {
        var query = db.KetQuaThis.AsNoTracking()
            .Include(result => result.SinhVien)
            .Include(result => result.KyThi)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            query = query.Where(result =>
                result.SinhVien.MaSinhVien.Contains(keyword) || result.SinhVien.HoTen.Contains(keyword));
        }

        if (Enum.TryParse<LoaiChungChi>(loai, out var typeFilter))
        {
            query = query.Where(result => result.KyThi.LoaiChungChi == typeFilter);
        }

        if (User.IsInRole("Student"))
        {
            var user = await userManager.GetUserAsync(User);
            query = user?.SinhVienId is int studentId
                ? query.Where(result => result.SinhVienId == studentId)
                : query.Where(_ => false);
        }

        var results = await query
            .OrderByDescending(result => result.KyThi.NgayThi)
            .ThenBy(result => result.SinhVien.MaSinhVien)
            .ToListAsync(cancellationToken);

        if (trangThai == "Dat")
        {
            results = results.Where(result => result.Diem >= GetThreshold(result.KyThi.LoaiChungChi)).ToList();
        }
        else if (trangThai == "ChuaDat")
        {
            results = results.Where(result => result.Diem < GetThreshold(result.KyThi.LoaiChungChi)).ToList();
        }

        ViewData["Search"] = search;
        ViewData["Loai"] = loai;
        ViewData["TrangThai"] = trangThai;
        ViewBag.Thresholds = Enum.GetValues<LoaiChungChi>()
            .ToDictionary(type => type, GetThreshold);
        return View(results);
    }

    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        await LoadOptionsAsync(cancellationToken);
        return View(new KetQuaThi());
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("SinhVienId,KyThiId,Diem")] KetQuaThi result,
        CancellationToken cancellationToken)
    {
        await ValidateReferencesAsync(result, cancellationToken);
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync(cancellationToken, result.SinhVienId, result.KyThiId);
            return View(result);
        }

        db.KetQuaThis.Add(result);
        await db.SaveChangesAsync(cancellationToken);
        TempData["Message"] = "Đã lưu kết quả thi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var result = await FindResultAsync(id, cancellationToken);
        if (result is null)
        {
            return NotFound();
        }

        if (!await CanViewAsync(result))
        {
            return Forbid();
        }

        ViewBag.Threshold = GetThreshold(result.KyThi.LoaiChungChi);
        return View(result);
    }

    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var result = await db.KetQuaThis.AsNoTracking()
            .FirstOrDefaultAsync(item => item.KetQuaThiId == id, cancellationToken);
        if (result is null)
        {
            return NotFound();
        }

        await LoadOptionsAsync(cancellationToken, result.SinhVienId, result.KyThiId);
        return View(result);
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("SinhVienId,KyThiId,Diem")] KetQuaThi input,
        CancellationToken cancellationToken)
    {
        await ValidateReferencesAsync(input, cancellationToken);
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync(cancellationToken, input.SinhVienId, input.KyThiId);
            return View(input);
        }

        var result = await db.KetQuaThis.FindAsync([id], cancellationToken);
        if (result is null)
        {
            return NotFound();
        }

        result.SinhVienId = input.SinhVienId;
        result.KyThiId = input.KyThiId;
        result.Diem = input.Diem;
        await db.SaveChangesAsync(cancellationToken);
        TempData["Message"] = "Đã cập nhật kết quả thi.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await FindResultAsync(id, cancellationToken);
        return result is null ? NotFound() : View(result);
    }

    [Authorize(Roles = "Admin,Staff")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var result = await db.KetQuaThis.FindAsync([id], cancellationToken);
        if (result is null)
        {
            return NotFound();
        }

        db.KetQuaThis.Remove(result);
        await db.SaveChangesAsync(cancellationToken);
        TempData["Message"] = "Đã xóa kết quả thi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<KetQuaThi?> FindResultAsync(int id, CancellationToken cancellationToken) =>
        await db.KetQuaThis.AsNoTracking()
            .Include(result => result.SinhVien)
            .Include(result => result.KyThi)
            .FirstOrDefaultAsync(result => result.KetQuaThiId == id, cancellationToken);

    private async Task<bool> CanViewAsync(KetQuaThi result)
    {
        if (!User.IsInRole("Student"))
        {
            return true;
        }

        var user = await userManager.GetUserAsync(User);
        return user?.SinhVienId == result.SinhVienId;
    }

    private async Task LoadOptionsAsync(
        CancellationToken cancellationToken,
        int? selectedStudentId = null,
        int? selectedExamId = null)
    {
        var students = await db.SinhViens.AsNoTracking()
            .OrderBy(student => student.MaSinhVien)
            .ToListAsync(cancellationToken);
        var exams = await db.KyThis.AsNoTracking()
            .OrderByDescending(exam => exam.NgayThi)
            .ToListAsync(cancellationToken);

        ViewBag.SinhVienOptions = students.Select(student => new SelectListItem(
            $"{student.MaSinhVien} - {student.HoTen}",
            student.SinhVienId.ToString(),
            student.SinhVienId == selectedStudentId));
        ViewBag.KyThiOptions = exams.Select(exam => new SelectListItem(
            $"{exam.TenKyThi} - {exam.LoaiChungChi} ({exam.NgayThi:dd/MM/yyyy})",
            exam.KyThiId.ToString(),
            exam.KyThiId == selectedExamId));
    }

    private async Task ValidateReferencesAsync(KetQuaThi result, CancellationToken cancellationToken)
    {
        if (!await db.SinhViens.AnyAsync(student => student.SinhVienId == result.SinhVienId, cancellationToken))
        {
            ModelState.AddModelError(nameof(result.SinhVienId), "Chọn sinh viên hợp lệ.");
        }

        if (!await db.KyThis.AnyAsync(exam => exam.KyThiId == result.KyThiId, cancellationToken))
        {
            ModelState.AddModelError(nameof(result.KyThiId), "Chọn kỳ thi hợp lệ.");
        }
    }
}