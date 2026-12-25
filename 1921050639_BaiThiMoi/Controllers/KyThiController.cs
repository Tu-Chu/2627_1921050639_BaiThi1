using _1921050639_BaiThiMoi.Data;
using _1921050639_BaiThiMoi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _1921050639_BaiThiMoi.Controllers;

[Authorize(Roles = "Admin")]
public class KyThiController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var exams = await db.KyThis.AsNoTracking()
            .OrderByDescending(exam => exam.NgayThi)
            .ThenBy(exam => exam.TenKyThi)
            .ToListAsync(cancellationToken);
        return View(exams);
    }

    public IActionResult Create() => View(new KyThi { NgayThi = DateTime.Today });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("TenKyThi,LoaiChungChi,NgayThi,DiaDiem")] KyThi exam,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(exam);
        }

        db.KyThis.Add(exam);
        await db.SaveChangesAsync(cancellationToken);
        TempData["Message"] = "Đã tạo kỳ thi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var exam = await db.KyThis.AsNoTracking()
            .FirstOrDefaultAsync(item => item.KyThiId == id, cancellationToken);
        return exam is null ? NotFound() : View(exam);
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var exam = await db.KyThis.AsNoTracking()
            .FirstOrDefaultAsync(item => item.KyThiId == id, cancellationToken);
        return exam is null ? NotFound() : View(exam);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("TenKyThi,LoaiChungChi,NgayThi,DiaDiem")] KyThi input,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var exam = await db.KyThis.FindAsync([id], cancellationToken);
        if (exam is null)
        {
            return NotFound();
        }

        exam.TenKyThi = input.TenKyThi;
        exam.LoaiChungChi = input.LoaiChungChi;
        exam.NgayThi = input.NgayThi;
        exam.DiaDiem = input.DiaDiem;
        await db.SaveChangesAsync(cancellationToken);
        TempData["Message"] = "Đã cập nhật kỳ thi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var exam = await db.KyThis.AsNoTracking()
            .FirstOrDefaultAsync(item => item.KyThiId == id, cancellationToken);
        return exam is null ? NotFound() : View(exam);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var exam = await db.KyThis.FindAsync([id], cancellationToken);
        if (exam is null)
        {
            return NotFound();
        }

        if (await db.KetQuaThis.AnyAsync(result => result.KyThiId == id, cancellationToken))
        {
            TempData["Error"] = "Không thể xóa kỳ thi đã có kết quả.";
            return RedirectToAction(nameof(Index));
        }

        db.KyThis.Remove(exam);
        await db.SaveChangesAsync(cancellationToken);
        TempData["Message"] = "Đã xóa kỳ thi.";
        return RedirectToAction(nameof(Index));
    }
}