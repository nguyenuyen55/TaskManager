namespace Web.TaskManager.DTO.User
{
    public class LoginDTO
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public bool IsSignUp { get; set; }
        public string Username { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
