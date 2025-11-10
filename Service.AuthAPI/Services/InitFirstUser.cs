using Service.AuthAPI.Core;

namespace Service.AuthAPI.Services
{
    public interface IInitFirstUser
    {
        void InitFirstUser()
        ;
    }
    public class InitService : IInitFirstUser
    {
        private IdentityContext _identityContext;//truy van db va thay doi db
        private IUserService _userService;// dat makhau cho admin
        private AppSettings _appSettings;// lay thong tin tai khoan
        public InitService(IdentityContext identityContext,
            IUserService userService,
            AppSettings appSettings)
        {
            _appSettings = appSettings;
            _identityContext = identityContext; 
            _userService = userService;
            if (_appSettings.AdminAccount == null)
            {
                throw new InvalidOperationException("AdminAccount settings are not configured.");
            }
        }
        public void InitFirstUser()
        {
            Console.WriteLine(_appSettings.AdminAccount);
            var admin = _identityContext.Users.FirstOrDefault(t => t.Email == _appSettings.AdminAccount.Email);
            if (admin == null)
            {
                admin = new Core.Entities.User()
                {
                    Id = 0,
                    Email = _appSettings.AdminAccount.Email,
                    UserName = _appSettings.AdminAccount.UserName,
                    Title = _appSettings.AdminAccount.FullName,
                    FullName = _appSettings.AdminAccount.FullName,
                    Role = Core.Enum.RoleEnum.Admin,
                    Status = Core.Enum.UserStatusEnum.active,
                    CreatedOn = DateTime.UtcNow,
                    Deleted = false
                };
                admin = _userService.SetPassword(admin, _appSettings.AdminAccount.Password);
                _identityContext.Users.Add(admin);
                _identityContext.SaveChanges();
            }
        }
    }
}
