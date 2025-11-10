using Service.AuthAPI.DTO;

namespace Service.AuthAPI.Services
{
    public class AppSettings
    {
        private IConfiguration _configuration;
        public AppSettings(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        private T Get<T>(string key = null)
        {
            if(string.IsNullOrWhiteSpace(key))
            {
                return _configuration.Get<T>();
            }
            if(_configuration.GetSection(key) == null)
            {
                return default;
            }
            return _configuration.GetSection(key).Get<T>();
        }
        public AdminAccountDTO AdminAccount => Get<AdminAccountDTO>("AdminAccount"); 
        public string JwtSecurityKey=>Get<string>("JwtSecurityKey");
    }
}
