using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class OrderItem
{
    public int IdOrderItem { get; set; }

    public int IdOrder { get; set; }

    public int IdShape { get; set; }

    public int IdProfile { get; set; }

    public int IdGlassUnit { get; set; }

    public int IdHardware { get; set; }

    public int IdLamination { get; set; }

    public int Count { get; set; }

    public decimal TotalCost { get; set; }

    public int Width { get; set; }

    public int Height { get; set; }

    public int? Radius { get; set; }

    public decimal Area { get; set; }

    public decimal Perimeter { get; set; }

    public int IdGlassFilm { get; set; }

    public virtual GlassFilm IdGlassFilmNavigation { get; set; } = null!;

    public virtual GlassUnit IdGlassUnitNavigation { get; set; } = null!;

    public virtual Hardware IdHardwareNavigation { get; set; } = null!;

    public virtual Lamination IdLaminationNavigation { get; set; } = null!;

    public virtual Order IdOrderNavigation { get; set; } = null!;

    public virtual Profile IdProfileNavigation { get; set; } = null!;

    public virtual WindowShape IdShapeNavigation { get; set; } = null!;

    public virtual ICollection<OrderComponent> OrderComponents { get; set; } = new List<OrderComponent>();

    public virtual ICollection<WindowSection> WindowSections { get; set; } = new List<WindowSection>();
}
