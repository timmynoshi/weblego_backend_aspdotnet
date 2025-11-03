using System;
using System.Collections.Generic;

namespace weblego_backend_aspdotnet.Models.Entities;

public partial class PhuongXa
{
    public string IdPhuongXa { get; set; } = null!;

    public string? IdTinhTp { get; set; }

    public string? TenPhuongXa { get; set; }

    public virtual TinhTp? IdTinhTpNavigation { get; set; }

    public virtual ICollection<NguoiDung> NguoiDungs { get; set; } = new List<NguoiDung>();
}
