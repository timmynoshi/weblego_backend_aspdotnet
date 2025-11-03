using System;
using System.Collections.Generic;

namespace weblego_backend_aspdotnet.Models.Entities;

public partial class ChiTietHoaDon
{
    public int IdHd { get; set; }

    public int IdSp { get; set; }

    public int? SoLuongSp { get; set; }

    public decimal? DonGia { get; set; }

    public decimal? ThanhTien { get; set; }

    public virtual HoaDon IdHdNavigation { get; set; } = null!;

    public virtual SanPham IdSpNavigation { get; set; } = null!;
}
