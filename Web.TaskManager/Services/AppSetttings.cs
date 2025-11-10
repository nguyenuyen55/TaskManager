using Web.TaskManager.DTO.Config;

namespace Web.TaskManager.Services
{
    public class AppSetttings
    {
        private IConfiguration _configuration;
        public AppSetttings(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        private T Get<T>(string key = null)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return _configuration.Get<T>();
            }
            if (_configuration.GetSection(key) == null)
            {
                return default;
            }
            return _configuration.GetSection(key).Get<T>();
        }
       public ServicesDTO Services => Get<ServicesDTO>("Services");
    }
    
}
