using System;
using System.Collections.Generic;

namespace WindowApp.Model;

public partial class TypesClient
{
    public int IdTypeClient { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Client> Clients { get; set; } = new List<Client>();
}
