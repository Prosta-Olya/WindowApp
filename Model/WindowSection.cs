using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class WindowSection
{
    public int IdSection { get; set; }

    public int IdOrderItem { get; set; }

    public int SectionNumber { get; set; }

    public int IdWindowType { get; set; }

    public int Width { get; set; }

    public int Height { get; set; }

    public bool HasVent { get; set; }

    public int? VentHeight { get; set; }

    public decimal SectionCost { get; set; }

    public string SectionPosition { get; set; } = null!;

    public bool IsArch { get; set; }

    public virtual OrderItem IdOrderItemNavigation { get; set; } = null!;

    public virtual WindowType IdWindowTypeNavigation { get; set; } = null!;
}
