using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class Profile
{
    public int IdProfile { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public string Unit { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
