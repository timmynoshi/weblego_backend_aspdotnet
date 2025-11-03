using System;
using System.Collections.Generic;

namespace weblego_backend_aspdotnet.Models.Entities;

public partial class SanPhamYeuThich
{
    public int IdNd { get; set; }

    public int IdSp { get; set; }

    public DateTime? NgayThem { get; set; }

    public virtual NguoiDung IdNdNavigation { get; set; } = null!;

    public virtual SanPham IdSpNavigation { get; set; } = null!;
}
