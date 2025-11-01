using System;
using System.Collections.Generic;

namespace SouvenirShop.Models;

public partial class Orderstatus
{
    public int StatusId { get; set; }

    public string StatusName { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
