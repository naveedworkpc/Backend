using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

public partial class Priority
{
    public virtual ICollection<WorkTask> WorkTasks { get; set; } = new List<WorkTask>();
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }
}
