using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class Component
{
    public int IdComponent { get; set; }

    public string Name { get; set; } = null!;

    public int IdCategory { get; set; }

    public virtual Category IdCategoryNavigation { get; set; } = null!;

    public virtual ICollection<OrderComponent> OrderComponents { get; set; } = new List<OrderComponent>();
}
