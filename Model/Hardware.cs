using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class Hardware
{
    public int IdHardware { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
