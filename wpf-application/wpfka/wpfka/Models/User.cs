using System;
using System.Collections.Generic;

namespace wpfka.Models;

public partial class User
{
    public string UserMail { get; set; } = null!;

    public int? RoleId { get; set; }

    public string? Surname { get; set; }

    public string? Name { get; set; }

    public string? LastName { get; set; }

    public string? Password { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Role? Role { get; set; }
}
