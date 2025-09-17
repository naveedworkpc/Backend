using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AmazonSellerApi.Models;

public partial class ComponentImage
{
    [Key] public int ImageId { get; set; }

    public int ComponentId { get; set; }

    public string? ImageName { get; set; }

    public string? Thumbnail { get; set; }

    public string? Path { get; set; }

    public string? CreatedBy { get; set; }

    public string? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public string? UpdatedDate { get; set; }

    public bool? IsPrimary { get; set; }

    public int ImageSize { get; set; }
}
