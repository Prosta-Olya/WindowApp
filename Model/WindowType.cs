using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class WindowType
{
    public int IdWindowType { get; set; }

    public string Name { get; set; } = null!;

    public decimal Coefficient { get; set; }

    public virtual ICollection<WindowSection> WindowSections { get; set; } = new List<WindowSection>();
}
