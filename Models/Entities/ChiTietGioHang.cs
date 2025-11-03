using System;
using System.Collections.Generic;

namespace weblego_backend_aspdotnet.Models.Entities;

public partial class ChiTietGioHang
{
    public int IdGh { get; set; }

    public int IdSp { get; set; }

    public int? SoLuong { get; set; }

    public virtual GioHang IdGhNavigation { get; set; } = null!;

    public virtual SanPham IdSpNavigation { get; set; } = null!;
}
