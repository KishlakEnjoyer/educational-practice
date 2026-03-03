using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ShoesAPI.Models;

public partial class OrderGood
{
    public int OrderId { get; set; }

    public string GoodArticle { get; set; } = null!;

    public int? Count { get; set; }

    public virtual Good GoodArticleNavigation { get; set; } = null!;
    [JsonIgnore]
    public virtual Order Order { get; set; } = null!;
}
