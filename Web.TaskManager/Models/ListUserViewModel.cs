using Web.TaskManager.DTO.Common;
using Web.TaskManager.DTO.User;

namespace Web.TaskManager.Models
{
    public class ListUserViewModel
    {
        public List<UserDTO> ListUser { get; set; }
        public BaseSearchDTO SearchModel { get; set; }
    }
}
