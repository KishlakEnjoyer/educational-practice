using System;
using System.Collections.Generic;

namespace wpfka.Models;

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

    public virtual Category? Category { get; set; }

    public virtual Manufacturer? Manufacturer { get; set; }

    public virtual ICollection<OrderGood> OrderGoods { get; set; } = new List<OrderGood>();

    public virtual Supplier? Supplier { get; set; }

    public virtual Unit? Unit { get; set; }

    public string displayImg => string.IsNullOrWhiteSpace(GoodImage) ? "C:\\Users\\Asus\\Desktop\\Материалы к заданию\\Модуль 2\\wpfka\\wpfka\\Resources\\picture.png" : "C:\\Users\\Asus\\Desktop\\Материалы к заданию\\Модуль 2\\wpfka\\wpfka\\Resources\\" + GoodImage;

    public string displayPrice => GoodDiscount > 0 ? $"-{GoodPrice}- -> {GoodPrice - (GoodPrice / 100 * GoodDiscount)}" : $"{GoodPrice}";

    public string bgHex => GoodDiscount > 15 ? "#2E8B57" : GoodsActualCount == 0 ? "#707ED7" : "#00FA9A";
}
