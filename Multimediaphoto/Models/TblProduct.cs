using System;
using System.Collections.Generic;

namespace Multimediaphoto.Models;

public partial class TblProduct
{
    public int ProductId { get; set; }

    public string? ProductName { get; set; }

    public double? Rate { get; set; }

    public double? Gst { get; set; }

    public int? StockQuantity { get; set; }

    public string? ProfilePhoto { get; set; }
}
