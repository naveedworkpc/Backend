using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AmazonSellerApi.Models;

public partial class SchedularLog
{
    [Key] public int Id { get; set; }

    public DateTime SceduledDate { get; set; }

    public int Count { get; set; }
}
