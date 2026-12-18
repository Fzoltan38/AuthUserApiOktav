using System;
using System.Collections.Generic;

namespace authUserApi.Models;

public partial class User
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public string Salt { get; set; } = null!;

    public DateTime? RegTime { get; set; }

    public int? ShoeSize { get; set; }

    public virtual ICollection<Role> Roles { get; set; } = new List<Role>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
