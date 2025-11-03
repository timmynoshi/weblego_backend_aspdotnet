using System;
using System.Collections.Generic;

namespace weblego_backend_aspdotnet.Models.Entities;

public partial class GioHang
{
    public int IdGh { get; set; }

    public int? IdNd { get; set; }

    public DateTime? NgayTao { get; set; }

    public virtual ICollection<ChiTietGioHang> ChiTietGioHangs { get; set; } = new List<ChiTietGioHang>();

    public virtual NguoiDung? IdNdNavigation { get; set; }
}
