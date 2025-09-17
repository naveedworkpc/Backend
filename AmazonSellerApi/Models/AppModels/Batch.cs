using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AmazonSellerApi.Models;

public partial class Batch
{

    [Key]
    public int id { get; set; }

    public int? batchtype { get; set; }

    public string? batchTypeSpecificData { get; set; }

    public string? Status { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public DateTime? InsertDate { get; set; }

    public string? ErrorDetail { get; set; }

    public DateTime? ScheduleDate { get; set; }
}
