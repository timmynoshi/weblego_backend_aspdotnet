using System;
using System.Collections.Generic;

namespace weblego_backend_aspdotnet.Models.Entities;

public partial class TaiKhoan
{
    public int IdTk { get; set; }

    public int? IdNd { get; set; }

    public string? TenDangNhap { get; set; }

    public string? Email { get; set; }

    public string? MatKhau { get; set; }

    public string? VaiTro { get; set; }

    public string? LoaiTk { get; set; }

    public bool? TrangThai { get; set; }

    public DateTime? NgayTao { get; set; }

    public DateTime? LanDangNhapCuoi { get; set; }

    public virtual NguoiDung? IdNdNavigation { get; set; }
}
