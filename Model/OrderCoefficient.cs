using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class OrderCoefficient
{
    public int IdOrderCoef { get; set; }

    public int IdOrder { get; set; }

    public int IdGlobCoef { get; set; }

    public decimal CoefAtOrder { get; set; }

    public virtual GlobalCoefficient IdGlobCoefNavigation { get; set; } = null!;

    public virtual Order IdOrderNavigation { get; set; } = null!;
}
