using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AmazonSellerApi.Models;

public partial class BatchProcess
{
    [Key] public int Id { get; set; }

    public int BodyId { get; set; }

    public DateTime ExecutionDate { get; set; }

    public string? SUserId { get; set; }

    public int Status { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime UpdatedDate { get; set; }

    public string StatusDescription { get; set; } = null!;

    public virtual ICollection<SkuBulkExecution> SkuBulkExecutions { get; set; } = new List<SkuBulkExecution>();
}
