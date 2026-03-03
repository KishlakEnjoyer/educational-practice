using System;
using System.Collections.Generic;

namespace wpfka.Models;

/// <summary>
/// 		
/// </summary>
public partial class Unit
{
    public int UnitId { get; set; }

    public string? UnitName { get; set; }

    public virtual ICollection<Good> Goods { get; set; } = new List<Good>();
}
