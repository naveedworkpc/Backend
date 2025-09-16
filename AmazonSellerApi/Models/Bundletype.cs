using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

public partial class Bundletype
{
    public virtual ICollection<SKU> SKUs { get; set; } = new List<SKU>();
    public int BundleTypeId { get; set; }

    public string? BundleTypeName { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }
}
