using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

public partial class Component
{
    public virtual Category? Category { get; set; }
    public virtual ICollection<SKUDetail> SKUDetails { get; set; } = new List<SKUDetail>();
    public virtual ICollection<ComponentBundle> ComponentBundles { get; set; } = new List<ComponentBundle>();
    public int ComponentId { get; set; }

    public int? CategoryId { get; set; }

    public string? ComponentName { get; set; }

    public decimal? ComponentCost { get; set; }

    public int Allow { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }
}
