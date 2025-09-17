using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

[Table("Priority")]
public partial class Priority
{
    [Key]
    public int Id { get; set; }
    public virtual ICollection<WorkTask> WorkTasks { get; set; } = new List<WorkTask>();
    public string? Name { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
