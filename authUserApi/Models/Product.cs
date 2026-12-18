using System;
using System.Collections.Generic;

namespace authUserApi.Models;

public partial class Product
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public int Price { get; set; }

    public string? Image { get; set; }

    public DateTime? RegTime { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
