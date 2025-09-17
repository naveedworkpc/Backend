using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AmazonSellerApi.Models;

public partial class UserSeller
{

    [Key]
    public string UserId { get; set; } = null!;

    public int SellerId { get; set; }

    public virtual Seller Seller { get; set; } = null!;

    public virtual AspNetUser User { get; set; } = null!;
}
