using System;
using System.Collections.Generic;

namespace weblego_backend_aspdotnet.Models.Entities;

public partial class TinhTp
{
    public string IdTinhTp { get; set; } = null!;

    public string? TenTinhTp { get; set; }

    public virtual ICollection<PhuongXa> PhuongXas { get; set; } = new List<PhuongXa>();
}
