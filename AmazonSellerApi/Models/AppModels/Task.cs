using System.ComponentModel.DataAnnotations;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace AmazonSellerApi.Models;

[Table("Task")]
public partial class WorkTask
{
    public virtual SKU? SKU { get; set; }
    public virtual Priority? Priority { get; set; }
    public int Id { get; set; }

    public int? WorkflowId { get; set; }

    public int? SKUId { get; set; }

    public int? PriorityId { get; set; }

    public string? AssignUserId { get; set; }

    public DateTime? DueDate { get; set; }

    public string? CreatedBy { get; set; }

    public string? Note { get; set; }

    public DateTime? CreatedDt { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDt { get; set; }

    public string? Status { get; set; }
}
