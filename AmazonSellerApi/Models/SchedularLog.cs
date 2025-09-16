using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

public partial class SchedularLog
{
    public int Id { get; set; }

    public DateTime SceduledDate { get; set; }

    public int Count { get; set; }
}
