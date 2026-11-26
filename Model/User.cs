using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class User
{
    public int IdUser { get; set; }

    public string FullName { get; set; } = null!;

    public int IdRole { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool Status { get; set; }

    public virtual Role IdRoleNavigation { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
