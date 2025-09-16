using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

public partial class Category
{
    public virtual Category? Parent { get; set; }
    public virtual ICollection<Category> Children { get; set; } = new List<Category>();
    public virtual ICollection<Component> Components { get; set; } = new List<Component>();
    public int CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public int? CategoryOrder { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public int? ParentId { get; set; }
}
