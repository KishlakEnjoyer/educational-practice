using System;
using System.Collections.Generic;

namespace ShoesAPI.Models;

public partial class Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public virtual ICollection<Good> Goods { get; set; } = new List<Good>();
}
