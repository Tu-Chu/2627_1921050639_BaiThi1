using System.ComponentModel.DataAnnotations;

namespace _1921050639_BaiThiMoi.Models;

public enum LoaiChungChi
{
    TOEIC,
    IELTS,
    VSTEP
}

public class KyThi
{
    public int KyThiId { get; set; }

    [Required(ErrorMessage = "Nhập tên kỳ thi.")]
    [StringLength(150)]
    [Display(Name = "Tên kỳ thi")]
    public string TenKyThi { get; set; } = string.Empty;

    [EnumDataType(typeof(LoaiChungChi), ErrorMessage = "Chọn loại chứng chỉ hợp lệ.")]
    [Display(Name = "Loại chứng chỉ")]
    public LoaiChungChi LoaiChungChi { get; set; } = LoaiChungChi.TOEIC;

    [Required(ErrorMessage = "Chọn ngày thi.")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày thi")]
    public DateTime NgayThi { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Nhập địa điểm thi.")]
    [StringLength(160)]
    [Display(Name = "Địa điểm")]
    public string DiaDiem { get; set; } = string.Empty;

    public ICollection<KetQuaThi> KetQuaThis { get; set; } = new List<KetQuaThi>();
}