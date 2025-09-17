using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

[Table("SKUDetail")]
public partial class SKUDetail
{
    public int? SKUId { get; set; }
    public int? ComponentId { get; set; }
    public decimal? ComponentCost { get; set; }
    public int? Qty { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public virtual SKU? SKU { get; set; }
    public virtual Component? Component { get; set; }
}
