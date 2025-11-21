using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanCaseApi.Application.Models
{
    public class ProductModel
    {
        public Guid Id { get; set; } 
        public string Name { get; set; }
        public double Price { get; set; }
        public double PriceSale { get; set; }
        public int StockAmount { get; set; }
        public Guid UserId { get; set; }
    }
}
