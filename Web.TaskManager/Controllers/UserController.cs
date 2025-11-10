using Microsoft.AspNetCore.Mvc;
using Web.TaskManager.DTO.Common;
using Web.TaskManager.DTO.User;
using Web.TaskManager.Models;
using Web.TaskManager.Services;

namespace Web.TaskManager.Controllers
{
    public class UserController : BaseController
    {
        private ILogger<UserController> _logger;
        private IAuthAPISevice _authAPISevice;
        public UserController(ILogger<UserController> logger,IAuthAPISevice authAPISevice)
        {
            _logger = logger;
            _authAPISevice = authAPISevice;
        }
        public async Task<IActionResult> List([FromQuery] BaseSearchDTO model)
        {
            if (!IsAdmin)
            {
                return RedirectToAction("accessDenied","auth");
            }
            var viewModel = new ListUserViewModel()
            {
                ListUser = new List<UserDTO>()
            };
            try
            {
                var listResponse = await _authAPISevice.Search(model);
                if (!listResponse.Success)
                {
                    throw new Exception( listResponse.Message );
                }
                model.Total = listResponse.Metadata.Total;
                viewModel.SearchModel = model;
                viewModel.ListUser=listResponse.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed:{ex.Message} \n {ex.StackTrace}");
                TempData["Message"]=ex.Message;
            }


            return View("list",viewModel);
        }
        public async Task<IActionResult> Save([FromForm] SaveUserDTO model)
        {
            if (!IsAdmin)
            {
                return RedirectToAction("acccessDenied", "auth");
            }
            try
            {
                if (model.Id == 0)
                {
                    var addUserResponse = await _authAPISevice.Add(new AddUserDTO()
                    {
                        UserName = model.UserName,
                        Password = model.Password,
                        Email = model.Email,
                        FullName = model.FullName,
                        Role = model.Role,
                        Status = model.Status,
                        Title = model.Title

                    });
                    if (!addUserResponse.Success)
                    {
                        throw new Exception(addUserResponse.Message);
                    }
                    TempData["Message"] = "Add user successfully";

                }
                else
                {
                    var updateUserResponse = await _authAPISevice.Update(new UpdateUserDTO()
                    {
                        Id = model.Id,
                        UserName = model.UserName,
                        Password = model.Password,
                        Email = model.Email,
                        FullName = model.FullName,
                        Role = model.Role,
                        Status = model.Status,
                        Title = model.Title

                    });
                    if (!updateUserResponse.Success)
                    {
                        throw new Exception(updateUserResponse.Message);
                    }
                    TempData["Message"] = "Update user successfully";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed: {ex.Message} \n {ex.StackTrace}");
                TempData["Message"] = ex.Message;
            }
            return RedirectToAction("list", "user");
        }
    }
}
