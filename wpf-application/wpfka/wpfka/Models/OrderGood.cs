using System;
using System.Collections.Generic;

namespace wpfka.Models;

public partial class OrderGood
{
    public int OrderId { get; set; }

    public string GoodArticle { get; set; } = null!;

    public int? Count { get; set; }

    public virtual Good GoodArticleNavigation { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;
}
