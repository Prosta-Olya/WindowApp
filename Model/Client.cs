using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class Client
{
    public int IdClient { get; set; }

    public string FullName { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int IdTypeClient { get; set; }

    public decimal DiscountPercent { get; set; }

    public decimal DiscountSum { get; set; }

    public virtual TypesClient IdTypeClientNavigation { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
