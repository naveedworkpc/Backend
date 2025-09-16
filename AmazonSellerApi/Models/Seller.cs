using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

public partial class Seller
{
    public int SellerId { get; set; }

    public string Name { get; set; } = null!;

    public string SellerKey { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ICollection<UserSeller> UserSellers { get; set; } = new List<UserSeller>();
    public virtual ICollection<SKU> SKUs { get; set; } = new List<SKU>();
}
