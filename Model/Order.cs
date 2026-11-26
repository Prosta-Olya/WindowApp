using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class Order
{
    public int IdOrder { get; set; }

    public int IdClient { get; set; }

    public int IdUser { get; set; }

    public DateOnly DateCreate { get; set; }

    public int IdStatus { get; set; }

    public decimal TotalCost { get; set; }

    public string Comment { get; set; } = null!;

    public decimal DiscountPercent { get; set; }

    public decimal DiscountSum { get; set; }

    public virtual Client IdClientNavigation { get; set; } = null!;

    public virtual StatusOrder IdStatusNavigation { get; set; } = null!;

    public virtual User IdUserNavigation { get; set; } = null!;

    public virtual ICollection<OrderCoefficient> OrderCoefficients { get; set; } = new List<OrderCoefficient>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
