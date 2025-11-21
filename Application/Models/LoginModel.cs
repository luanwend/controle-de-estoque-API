using LuanCaseApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanCaseApi.Application.Models
{
    public class LoginModel
    {
        public UserReturnModel? User { get; set; }

        public string Token { get; set; }

        public DateTime DateExpires { get; set; }

    }
}
