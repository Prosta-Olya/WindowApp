using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class OrderComponent
{
    public int Id { get; set; }

    public int IdOrderItem { get; set; }

    public int IdComponent { get; set; }

    public int Count { get; set; }

    public decimal PriceAtOrder { get; set; }

    public virtual Component IdComponentNavigation { get; set; } = null!;

    public virtual OrderItem IdOrderItemNavigation { get; set; } = null!;
}
