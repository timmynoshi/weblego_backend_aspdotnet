using System;
using System.Collections.Generic;

namespace weblego_backend_aspdotnet.Models.Entities;

public partial class ChiTietThanhToan
{
    public int IdTt { get; set; }

    public int? IdHd { get; set; }

    public decimal? SoTien { get; set; }

    public string? PhuongThuc { get; set; }

    public string? TrangThai { get; set; }

    public string? MaGiaoDich { get; set; }

    public DateTime? NgayThanhToan { get; set; }

    public virtual HoaDon? IdHdNavigation { get; set; }
}
