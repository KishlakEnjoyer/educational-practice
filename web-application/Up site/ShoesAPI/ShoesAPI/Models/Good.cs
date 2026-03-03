using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ShoesAPI.Models;

public partial class Good
{
    public string GoodArticle { get; set; } = null!;

    public string GoodName { get; set; } = null!;

    public int? UnitId { get; set; }

    public float? GoodPrice { get; set; }

    public int? SupplierId { get; set; }

    public int? ManufacturerId { get; set; }

    public int? CategoryId { get; set; }

    public int? GoodDiscount { get; set; }

    public int? GoodsActualCount { get; set; }

    public string? GoodDescription { get; set; }

    public string? GoodImage { get; set; }

    public int? GoodStatus { get; set; }
    [JsonIgnore]
    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
    [JsonIgnore]
    public virtual Category? Category { get; set; }
    [JsonIgnore]
    public virtual Manufacturer? Manufacturer { get; set; }
    [JsonIgnore]
    public virtual ICollection<OrderGood> OrderGoods { get; set; } = new List<OrderGood>();
    [JsonIgnore]
    public virtual Supplier? Supplier { get; set; }
    [JsonIgnore]
    public virtual Unit? Unit { get; set; }
}
