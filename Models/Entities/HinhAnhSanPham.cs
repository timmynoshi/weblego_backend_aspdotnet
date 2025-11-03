using System;
using System.Collections.Generic;

namespace weblego_backend_aspdotnet.Models.Entities;

public partial class HinhAnhSanPham
{
    public int IdHasp { get; set; }

    public int? IdSp { get; set; }

    public string? UrlHinhAnh { get; set; }

    public int? ThuTu { get; set; }

    public virtual SanPham? IdSpNavigation { get; set; }
}
