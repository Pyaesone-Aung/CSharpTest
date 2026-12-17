using System;
using System.Collections.Generic;

namespace Database_EFCore.AppDbContextModels;

public partial class TblSale
{
    public int SaleId { get; set; }

    public string? ProductName { get; set; }

    public string? Category { get; set; }

    public int? Quantity { get; set; }

    public decimal? TotalAmount { get; set; }

    public DateOnly? SaleDate { get; set; }
}
