using System;
using System.Collections.Generic;

namespace weblego_backend_aspdotnet.Models.Entities;

public partial class LichSuChat
{
    public int IdNd { get; set; }

    public DateTime? Ngay { get; set; }

    public string? CauHoi { get; set; }

    public string? CauTraLoi { get; set; }

    public bool? HoiTroLyAo { get; set; }

    public virtual NguoiDung IdNdNavigation { get; set; } = null!;
}
