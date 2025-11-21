using LuanCaseApi.Application.Models;
using LuanCaseApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LuanCaseApi.Application.Services.Interfaces
{
    public interface IChatService
    {
         Task<ResponseModel> GetChatMessagesAsync(string userId, string recipientId, int skip, int take);
        
        Task<ResponseModel> CreateMessage(ChatModel chat);
        Task<ResponseModel> GetChats(string userId, string? search);

        Task<ResponseModel> setVisualized(string userId, string recipientId);
    }
}
