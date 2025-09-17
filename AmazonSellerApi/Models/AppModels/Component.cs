using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AmazonSellerApi.Models;

[Table("Component")]
public partial class Component
{
    [Key]
    public int ComponentId { get; set; }
    public virtual Category? Category { get; set; }

    [JsonIgnore]
    public virtual ICollection<SKUDetail> SKUDetails { get; set; } = new List<SKUDetail>();

    [JsonIgnore]
    public virtual ICollection<ComponentBundle> ComponentBundles { get; set; } = new List<ComponentBundle>();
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
