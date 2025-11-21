using LuanCaseApi.Application.Models;
using LuanCaseApi.Domain.Enums;
using LuanCaseApi.Persistence.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanCaseApi.Application.Services.Interfaces
{
    public interface INotificationService
    {
        Task<ResponseModel> GetNotifications(int skip, int take, string userId);
        Task<ResponseModel> CreateNotification(NotificationModel notification);
        Task<ResponseModel> GetUserNotifications(string id);
        Task<ResponseModel> setVisualized(Guid id);
        Task<ResponseModel> setAllVisualized(string userId);
    }
}
