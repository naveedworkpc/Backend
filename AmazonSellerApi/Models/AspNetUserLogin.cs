using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AmazonSellerApi.Models
{
    [Table("AspNetUserLogins")]
    [PrimaryKey(nameof(LoginProvider), nameof(ProviderKey), nameof(UserId))]
    public partial class AspNetUserLogin
    {
        public string LoginProvider { get; set; } = null!;
        public string ProviderKey { get; set; } = null!;
        public string UserId { get; set; } = null!;
        public virtual AspNetUser User { get; set; } = null!;
    }
}
