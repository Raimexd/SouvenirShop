using System;
using System.Collections.Generic;

namespace SouvenirShop.Models;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int OrderId { get; set; }

    public DateTime? PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public int MethodId { get; set; }

    public virtual Paymentmethod Method { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;
}
