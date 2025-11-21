using LuanCaseApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanCaseApi.Application.Models
{
    public class NotificationModel
    {
            public string CreationUserId { get; set; }
            public string? ProductName { get; set; }
            public int? Qtd { get; set; }
            public Guid? MoveId { get; set; }
            public eType Type { get; set; }
    }
}
