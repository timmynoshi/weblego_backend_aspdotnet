using System;
using System.Collections.Generic;

namespace weblego_backend_aspdotnet.Models.Entities;

public partial class HoaDon
{
    public int IdHd { get; set; }

    public int? IdNd { get; set; }

    public string? DiaChiGiaoHang { get; set; }

    public DateTime? NgayDatHang { get; set; }

    public string? TrangThaiDonHang { get; set; }

    public decimal? TongTien { get; set; }

    public string? MaVanDon { get; set; }

    public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();

    public virtual ICollection<ChiTietThanhToan> ChiTietThanhToans { get; set; } = new List<ChiTietThanhToan>();

    public virtual NguoiDung? IdNdNavigation { get; set; }
}
