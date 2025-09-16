using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

public partial class SKUDetail_Cardinal
{
    public int? SKUId { get; set; }

    public int? ComponentId { get; set; }

    public decimal? ComponentCost { get; set; }

    public int? Qty { get; set; }
}
