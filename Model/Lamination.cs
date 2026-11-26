using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class Lamination
{
    public int IdLamination { get; set; }

    public string NameColor { get; set; } = null!;

    public decimal Coefficient { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
