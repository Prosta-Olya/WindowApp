using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class WindowShape
{
    public int IdShape { get; set; }

    public string Name { get; set; } = null!;

    public decimal ShapeCoefficient { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
