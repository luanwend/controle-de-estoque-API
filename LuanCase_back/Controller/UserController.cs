using LuanCaseApi.Application.Models;
using LuanCaseApi.Application.Services;
using LuanCaseApi.Application.Services.Interfaces;
using LuanCaseApi.Domain.Entities;
using LuanCaseApi.Domain.Enums;
using LuanCaseApi.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using System.Security.Principal;

namespace LuanCaseApi.Controller
{
    [ApiController]
    [Route("[controller]")]
    //[Authorize("Bearer")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpGet]
        [Route("get")]
        public async Task<IActionResult> GetAsync(string? id)
        {
            return new ResponseHelper().CreateResponse(await _userService.GetAsync(id));
        }

        [HttpPost]
        [Route("post")]
        public async Task<IActionResult> CreateUser(UserModel user)
        {
            return new ResponseHelper().CreateResponse(await _userService.CreateUser(user));
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login(UserModel user)
        {
            return new ResponseHelper().CreateResponse(await _userService.Login(user));
        }
        [HttpPut]
        [Route("edit-password")]
        public async Task<IActionResult> UpdatePassword(string email,string oldPassword,string newPassword)
        {
            return new ResponseHelper().CreateResponse(await _userService.ChangePassword(email,oldPassword,newPassword));
        }
        [HttpGet]
        [Route("send-email")]
        public async Task<IActionResult> SendEmail([FromQuery]string email)
        {
           return new ResponseHelper().CreateResponse(await _userService.sendEmail(email));
        }
        [HttpPut]
        [Route("edit-email-password")]
        public async Task<IActionResult> UpdateEmailPassword(string id, string newPassword)
        {
            return new ResponseHelper().CreateResponse(await _userService.ChangeEmailPassword(id, newPassword));
        }
        [HttpPost]
        [Route("update-avatar")]
        public async Task<IActionResult> UpdateAvatar([FromForm]AvatarModel model) //AvatarModel model
        {
            return new ResponseHelper().CreateResponse(await _userService.UploadAvatar(model));
        }
        [HttpGet]
        [Route("getbyid")]
        public async Task<IActionResult> GetUsertById(string id)
        {
            return new ResponseHelper().CreateResponse(await _userService.GetUserById(id));
        }
        [HttpGet]
        [Route("get-user-by-name")]
        public async Task<IActionResult> GetUsertByName(string? search)
        {
            return new ResponseHelper().CreateResponse(await _userService.GetUsersByName(search));
        }

        [HttpPut]
        [Route("edit-permission")]
        public async Task<IActionResult> UpdatePermission(UserModel user)
        {
            return new ResponseHelper().CreateResponse(await _userService.UpdateUserPermission(user));
        }
    }
}
