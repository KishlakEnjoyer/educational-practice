using System;
using System.Collections.Generic;

namespace ShoesAPI.Models;

public partial class Cart
{
    public string UserEmail { get; set; } = null!;

    public string GoodId { get; set; } = null!;

    public int Count { get; set; }

    public virtual Good Good { get; set; } = null!;

    public virtual User UserEmailNavigation { get; set; } = null!;
}
