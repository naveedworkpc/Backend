using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AmazonSellerApi.Models;

[Table("AspNetRoles")]
public partial class AspNetRole
{
    [Key]
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    [JsonIgnore]
    public virtual ICollection<AspNetUser> Users { get; set; } = new List<AspNetUser>();
}
