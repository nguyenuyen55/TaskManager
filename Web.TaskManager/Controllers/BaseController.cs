using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.TaskManager.Core.Enum;

namespace Web.TaskManager.Controllers
{
    [Authorize]
    public class BaseController : Controller
    {
        public List<string> Roles
        {
            get
            {
                return User?.Claims?.Where(t => t.Type == "Roles")?.Select(t => t.Value).ToList();
            }
        }
        public bool IsAdmin
        {
            get
            {
                return Roles.Any(t=>t==RoleEnum.Admin.ToString());
            }
        }
        public int UserId
        {
            get
            {
                return int.Parse( User?.Claims?.FirstOrDefault(t=>t.Type=="UserId")?.Value??"0");
            }
        }

    }
}
