using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AmazonSellerApi.Models;

[Table("Category")]
public partial class Category
{
    [Key]
    public int CategoryId { get; set; }
    public virtual Category? Parent { get; set; }
    [JsonIgnore]
    public virtual ICollection<Category> Children { get; set; } = new List<Category>();

    [JsonIgnore]
    public virtual ICollection<Component> Components { get; set; } = new List<Component>();
    public string? CategoryName { get; set; }
    public int? CategoryOrder { get; set; }
    public bool? IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public int? ParentId { get; set; }
}
