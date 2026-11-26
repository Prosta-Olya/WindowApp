using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class GlobalCoefficient
{
    public int IdGlobCoef { get; set; }

    public string Name { get; set; } = null!;

    public decimal Coefficient { get; set; }

    public virtual ICollection<OrderCoefficient> OrderCoefficients { get; set; } = new List<OrderCoefficient>();
}
