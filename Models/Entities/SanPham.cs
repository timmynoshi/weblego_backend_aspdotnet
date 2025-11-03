using System;
using System.Collections.Generic;

namespace weblego_backend_aspdotnet.Models.Entities;

public partial class SanPham
{
    public int IdSp { get; set; }

    public string? MaSp { get; set; }

    public string? TenSp { get; set; }

    public int? ChuDe { get; set; }

    public int? DoTuoi { get; set; }

    public decimal? DonGia { get; set; }

    public int? SoLuongGach { get; set; }

    public string? HinhAnhSp { get; set; }

    public int? SltonKho { get; set; }

    public virtual ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; } = new List<ChiTietGioHang>();

    public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();

    public virtual ChuDe? ChuDeNavigation { get; set; }

    public virtual ICollection<HinhAnhSanPham> HinhAnhSanPhams { get; set; } = new List<HinhAnhSanPham>();

    public virtual ICollection<SanPhamYeuThich> SanPhamYeuThiches { get; set; } = new List<SanPhamYeuThich>();
}
