using System;
using System.Collections.Generic;

namespace wpfka.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public DateOnly? OrderDate { get; set; }

    public DateOnly? DeliverDate { get; set; }

    public int? PickupId { get; set; }

    public string? UserEmail { get; set; }

    public string? OrderCode { get; set; }

    public int? StatusId { get; set; }

    public virtual ICollection<OrderGood> OrderGoods { get; set; } = new List<OrderGood>();

    public virtual PickupPoint? Pickup { get; set; }

    public virtual OrderStatus? Status { get; set; }

    public virtual User? UserEmailNavigation { get; set; }

    public string displayAddress => $"г.{Pickup?.PickupCity}, ул.{Pickup?.PickupStreet}, д.{Pickup?.PickupNumHouse}";
}
