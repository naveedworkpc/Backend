using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AmazonSellerApi.Models;

[Table("Seller")]
public partial class Seller
{
    [Key]
    public int SellerId { get; set; }
    public string Name { get; set; } = null!;
    public string SellerKey { get; set; } = null!;
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
    [JsonIgnore]
    public virtual ICollection<UserSeller> UserSellers { get; set; } = new List<UserSeller>();

    [JsonIgnore]
    public virtual ICollection<SKU> SKUs { get; set; } = new List<SKU>();
}
