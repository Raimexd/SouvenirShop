using System;
using System.Collections.Generic;

namespace SouvenirShop.Models;

public partial class Paymentmethod
{
    public int MethodId { get; set; }

    public string MethodName { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
