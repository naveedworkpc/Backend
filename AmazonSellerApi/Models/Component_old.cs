using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

public partial class Component_old
{
    public int ComponentId { get; set; }

    public int? CategoryId { get; set; }

    public string? ComponentName { get; set; }

    public decimal? ComponentCost { get; set; }

    public int Allow { get; set; }

    public bool? IsActive { get; set; }
}
