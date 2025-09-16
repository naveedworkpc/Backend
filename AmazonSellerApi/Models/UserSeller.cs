using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

public partial class UserSeller
{
    public string UserId { get; set; } = null!;

    public int SellerId { get; set; }

    public virtual Seller Seller { get; set; } = null!;

    public virtual AspNetUser User { get; set; } = null!;
}
