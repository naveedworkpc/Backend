using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AmazonSellerApi.Models;

[Table("Bundletype")]
public partial class Bundletype
{
    [Key]
    public int BundleTypeId { get; set; }
    [JsonIgnore]
    public virtual ICollection<SKU> SKUs { get; set; } = new List<SKU>();
    public string? BundleTypeName { get; set; }
    public bool? IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
