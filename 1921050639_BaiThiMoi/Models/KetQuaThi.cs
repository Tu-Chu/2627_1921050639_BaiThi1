using System.ComponentModel.DataAnnotations;

namespace _1921050639_BaiThiMoi.Models;

public class KetQuaThi
{
    public int KetQuaThiId { get; set; }

    [Display(Name = "Sinh viên")]
    public int SinhVienId { get; set; }
    public SinhVien SinhVien { get; set; } = null!;

    [Display(Name = "Kỳ thi")]
    public int KyThiId { get; set; }
    public KyThi KyThi { get; set; } = null!;

    [Range(typeof(decimal), "0", "1000", ErrorMessage = "Điểm phải từ 0 đến 1000.")]
    [Display(Name = "Điểm thi")]
    public decimal Diem { get; set; }

}