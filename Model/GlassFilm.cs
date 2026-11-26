using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class GlassFilm
{
    public int IdGlassFilm { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public string Description { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
