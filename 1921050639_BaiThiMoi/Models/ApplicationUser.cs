using Microsoft.AspNetCore.Identity;

namespace _1921050639_BaiThiMoi.Models;

public class ApplicationUser : IdentityUser<int>
{
    public int? SinhVienId { get; set; }
    public SinhVien? SinhVien { get; set; }
}