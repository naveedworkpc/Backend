using System;
using System.Collections.Generic;

namespace AmazonSellerApi.Models;

public partial class history_store
{
    public DateTime timemark { get; set; }

    public string table_name { get; set; } = null!;

    public string pk_date_src { get; set; } = null!;

    public string pk_date_dest { get; set; } = null!;

    public short record_state { get; set; }
}
