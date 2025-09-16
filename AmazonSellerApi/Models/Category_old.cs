using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

public partial class Category_old
{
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
