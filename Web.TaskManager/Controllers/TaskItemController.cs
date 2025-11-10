using Microsoft.AspNetCore.Mvc;

namespace Web.TaskManager.Controllers
{
    public class TaskItemController : BaseController
    {
        public IActionResult List()
        {
            return View();
        }
    }
}
