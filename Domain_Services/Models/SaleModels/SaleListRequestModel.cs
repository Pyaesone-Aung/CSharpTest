using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain_Services.Models.SaleModels;

public class SaleListRequestModel
{

}

public class SaleListResponseModel
{
    public List<SaleModel> Sales { get; set; } = new List<SaleModel>();
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
}

public class  SaleModel
{
    public string ProductName { get; set; } 
    public int? Quantity { get; set; }
    public decimal? TotalAmount { get; set; }

    public DateOnly? SaleDate { get; set; }
}
