using System.ComponentModel.DataAnnotations;

namespace _1921050639_BaiThiMoi.Models;

public class SinhVien
{
    public int SinhVienId { get; set; }

    [Required(ErrorMessage = "Nhập mã sinh viên.")]
    [StringLength(20)]
    [Display(Name = "Mã sinh viên")]
    public string MaSinhVien { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nhập họ tên sinh viên.")]
    [StringLength(120)]
    [Display(Name = "Họ và tên")]
    public string HoTen { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [StringLength(160)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Nhập lớp.")]
    [StringLength(40)]
    [Display(Name = "Lớp")]
    public string Lop { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nhập khoa.")]
    [StringLength(100)]
    [Display(Name = "Khoa")]
    public string Khoa { get; set; } = string.Empty;

    public ICollection<KetQuaThi> KetQuaThis { get; set; } = new List<KetQuaThi>();
}