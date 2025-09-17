using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

[Table("SkuBulkExecution")]
public partial class SkuBulkExecution
{
    [Key]
    public int Id { get; set; }
    public DateTime ExecutionDate { get; set; }
    public int? UserId { get; set; }
    public int SkuId { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal ProposedSellingPrice { get; set; }
    public int Status { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
    public string? SUserId { get; set; }
    public int? BatchId { get; set; }
    public string StatusDescription { get; set; } = null!;
    public virtual BatchProcess? Batch { get; set; }
    public virtual SKU Sku { get; set; } = null!;
}
