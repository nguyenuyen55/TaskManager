using Microsoft.AspNetCore.Mvc;
using Service.AuthAPI.Core.Entities;
using Service.AuthAPI.DTO;
using Service.AuthAPI.Services;

namespace Service.AuthAPI.Controllers
{
    public class UserController : BaseApiController
    {
        private IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService; 
        }
        [HttpPut("add")]
        public async Task<ResponseDataDTO<bool>> Add([FromBody] AddUserDTO model)
        {
            return await HandleException(_userService.Add(model));
        }
        [HttpPost("update")]
        public async Task<ResponseDataDTO<bool>> Update([FromBody] UpdateUserDTO model)
        {
            return await HandleException(_userService.Update(model));
        } 
        [HttpGet("search")]
        public async Task<ResponseDataDTO<List<User>>> Search([FromQuery] BaseSearchDTO model)
        {
           var result= await HandleException(_userService.Search(model));
            result.Metadata=new Metadata() { PageIndex=model.PageIndex, PageSize=model.PageSize ,Total=model.Total};
            return result;
        }

    }
}
