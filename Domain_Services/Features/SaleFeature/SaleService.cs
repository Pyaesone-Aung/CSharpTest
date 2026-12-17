using Database_EFCore.AppDbContextModels;
using Domain_Services.Models.SaleModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain_Services.Features.SaleFeature;

public class SaleService
{
    private readonly AppDbContext _db;

    public SaleService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<SaleListResponseModel> GetSalesAsync(SaleListRequestModel request)
    {
        try
        {
            var sales = await _db.TblSales
                                 .AsNoTracking()
                                 .ToListAsync();
            List<SaleModel> saleList = new List<SaleModel>();
            foreach (var sale in sales)
            {
                SaleModel model = new SaleModel
                {
                    
                    ProductName = sale.ProductName,
                    Quantity = sale.Quantity,
                    TotalAmount = sale.TotalAmount,
                    SaleDate = sale.SaleDate
                };
                saleList.Add(model);
            }
            return new SaleListResponseModel
            {
                Sales = saleList,
                IsSuccess = true,
                Message = "Sales fetched successfully"
            };
        }
        catch (Exception ex)
        {
            return new SaleListResponseModel
            {
                IsSuccess = false,
                Message = $"Error fetching sales: {ex.Message}"
            };
        }
    }   
}
