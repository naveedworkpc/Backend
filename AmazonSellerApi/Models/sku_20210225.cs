using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

public partial class sku_20210225
{
    public int SKUId { get; set; }

    public string? SKUCode { get; set; }

    public int? BundleTypeId { get; set; }

    public decimal? ComponentCost { get; set; }

    public decimal? ShippingFee { get; set; }

    public decimal? SellingPrice { get; set; }

    public decimal? AmazonFee { get; set; }

    public decimal? TotalCost { get; set; }

    public string? ASINNumber { get; set; }

    public string? PTitle { get; set; }

    public string? MainImageUrl { get; set; }

    public string? SellerKey { get; set; }
}
