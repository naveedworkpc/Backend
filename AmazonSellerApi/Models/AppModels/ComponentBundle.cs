using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

[Table("ComponentBundle")]
public partial class ComponentBundle
{
    public int ComponentId { get; set; }
    public int BundleTypeId { get; set; }
    public virtual Bundletype? BundleType { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
