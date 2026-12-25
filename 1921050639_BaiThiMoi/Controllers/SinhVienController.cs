using _1921050639_BaiThiMoi.Data;
using _1921050639_BaiThiMoi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _1921050639_BaiThiMoi.Controllers;

[Authorize(Roles = "Admin,Staff")]
public class SinhVienController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(
        string? search,
        string? lop,
        string? khoa,
        CancellationToken cancellationToken)
    {
        var query = db.SinhViens.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            query = query.Where(student => student.MaSinhVien.Contains(keyword) || student.HoTen.Contains(keyword));
        }

        if (!string.IsNullOrWhiteSpace(lop))
        {
            query = query.Where(student => student.Lop == lop);
        }

        if (!string.IsNullOrWhiteSpace(khoa))
        {
            query = query.Where(student => student.Khoa == khoa);
        }

        ViewData["Search"] = search;
        ViewData["SelectedLop"] = lop;
        ViewData["SelectedKhoa"] = khoa;
        ViewBag.LopOptions = await db.SinhViens.AsNoTracking()
            .Select(student => student.Lop).Distinct().OrderBy(value => value).ToListAsync(cancellationToken);
        ViewBag.KhoaOptions = await db.SinhViens.AsNoTracking()
            .Select(student => student.Khoa).Distinct().OrderBy(value => value).ToListAsync(cancellationToken);

        var students = await query.OrderBy(student => student.MaSinhVien).ToListAsync(cancellationToken);
        return View(students);
    }

    public IActionResult Create() => View(new SinhVien());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("MaSinhVien,HoTen,Email,Lop,Khoa")] SinhVien student,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(student);
        }

        db.SinhViens.Add(student);
        await db.SaveChangesAsync(cancellationToken);
        TempData["Message"] = "Đã thêm sinh viên.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var student = await db.SinhViens.AsNoTracking()
            .FirstOrDefaultAsync(item => item.SinhVienId == id, cancellationToken);
        return student is null ? NotFound() : View(student);
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var student = await db.SinhViens.AsNoTracking()
            .FirstOrDefaultAsync(item => item.SinhVienId == id, cancellationToken);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("MaSinhVien,HoTen,Email,Lop,Khoa")] SinhVien input,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var student = await db.SinhViens.FindAsync([id], cancellationToken);
        if (student is null)
        {
            return NotFound();
        }

        student.MaSinhVien = input.MaSinhVien;
        student.HoTen = input.HoTen;
        student.Email = input.Email;
        student.Lop = input.Lop;
        student.Khoa = input.Khoa;
        await db.SaveChangesAsync(cancellationToken);
        TempData["Message"] = "Đã cập nhật sinh viên.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var student = await db.SinhViens.AsNoTracking()
            .FirstOrDefaultAsync(item => item.SinhVienId == id, cancellationToken);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var student = await db.SinhViens.FindAsync([id], cancellationToken);
        if (student is null)
        {
            return NotFound();
        }

        if (await db.KetQuaThis.AnyAsync(result => result.SinhVienId == id, cancellationToken))
        {
            TempData["Error"] = "Không thể xóa sinh viên đã có kết quả thi.";
            return RedirectToAction(nameof(Index));
        }

        db.SinhViens.Remove(student);
        await db.SaveChangesAsync(cancellationToken);
        TempData["Message"] = "Đã xóa sinh viên.";
        return RedirectToAction(nameof(Index));
    }
}