using LuanCaseApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanCaseApi.Application.Models
{
    public class ReturnMovementModel
    {
        public Guid Id { get; set; }
        public string ProductName { get; set; }

        public int Qtd { get; set; }

 
        public eMove Move { get; set; }

    }
}
