using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class GlassUnit
{
    public int IdGlassUnit { get; set; }

    public string Name { get; set; } = null!;

    public int CountCell { get; set; }

    public decimal Price { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
