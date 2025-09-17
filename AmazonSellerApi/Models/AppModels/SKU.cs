using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AmazonSellerApi.Models;

[Table("SKU")]
public partial class SKU
{
    [Key]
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
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
    [JsonIgnore]
    public virtual ICollection<SkuBulkExecution> SkuBulkExecutions { get; set; } = new List<SkuBulkExecution>();

    [JsonIgnore]
    public virtual ICollection<SKUDetail> SKUDetails { get; set; } = new List<SKUDetail>();
    public virtual Seller? Seller { get; set; }
    public virtual Bundletype? BundleType { get; set; }
}
