using Web.TaskManager.Core.Enum;

namespace Web.TaskManager.DTO.User
{
    public class UserDTO
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string UserName { get; set; } = null!;

        public string Email { get; set; } = null!;


        public string Title { get; set; }

        public UserStatusEnum Status { get; set; }

        public RoleEnum Role { get; set; }

        public DateTime CreatedOn { get; set; }

        public DateTime? ModifiedOn { get; set; }

        public bool Deleted { get; set; }

    }
}
