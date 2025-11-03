using System;
using System.Collections.Generic;

namespace weblego_backend_aspdotnet.Models.Entities;

public partial class ChuDe
{
    public int IdCd { get; set; }

    public string? TenChuDe { get; set; }

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
