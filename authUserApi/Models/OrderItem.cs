using System;
using System.Collections.Generic;

namespace authUserApi.Models;

public partial class OrderItem
{
    public Guid OrderId { get; set; }

    public Guid ProductId { get; set; }

    public int Size { get; set; }

    public int Quantity { get; set; }

    public int UnitPrice { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
