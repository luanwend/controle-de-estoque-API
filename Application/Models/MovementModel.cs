using LuanCaseApi.Domain.Entities;
using LuanCaseApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanCaseApi.Application.Models
{
    public class MovementModel
    {
        public Guid Id { get; set; }
        public string ProductName { get; set; }

        public double PriceUnit { get; set; }

        public int Qtd { get; set; }

        public double PriceTotal { get; set; }

        public eMove Move { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public Guid ProductId { get; set; }
        
        public Guid UserId { get; set; }
    }
}
