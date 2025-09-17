using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AmazonSellerApi.Models;

public partial class BatchType
{
    [Key] public int batchTypeID { get; set; }

    public string? BatchTypename { get; set; }
}
