using System;
using System.Collections.Generic;

namespace wpfka.Models;

public partial class PickupPoint
{
    public int PickupId { get; set; }

    public string? PickupIndex { get; set; }

    public string? PickupCity { get; set; }

    public string? PickupStreet { get; set; }

    public string? PickupNumHouse { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public string displayAddress => $"{PickupId} г.{PickupCity}, ул.{PickupStreet}, д.{PickupNumHouse}";
}
