using Newtonsoft.Json;
using System.Net.WebSockets;
using Web.TaskManager.DTO.Common;
using Web.TaskManager.DTO.User;

namespace Web.TaskManager.Services
{
    public interface IAuthAPISevice
    {
        Task<ResponseDataDTO<string>> Login(LoginDTO loginDTO);
        Task<ResponseDataDTO<bool>> Add(AddUserDTO addUserDTO);
        Task<ResponseDataDTO<bool>> Update(UpdateUserDTO model);
        Task<ResponseDataDTO<List<UserDTO>>> Search(BaseSearchDTO model);
    }
    public class AuthApiService : IAuthAPISevice
    {
        private ILogger<AuthApiService> _logger;
        private AppSetttings _appSetttings;
        public AuthApiService(ILogger<AuthApiService> logger, AppSetttings appSetttings)
        {
            _logger = logger;
            _appSetttings = appSetttings;
        }

        public async Task<ResponseDataDTO<bool>> Add(AddUserDTO addUserDTO)
        {
            var url = $"{_appSetttings.Services.AuthApiUri}/api/User/add";
            using (var client = new HttpClient())
            {
                try
                {
                    var jsonData = JsonConvert.SerializeObject(addUserDTO);
                    var requestContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
                    var response = await client.PutAsync(url, requestContent);
                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError("Add Status = " + response.StatusCode);

                    }
                    var data = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<ResponseDataDTO<bool>>(data);
                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError("Add ex url = " + url);
                    _logger.LogError($"Error: {ex.Message}");
                }
                finally
                {
                    client.Dispose();
                }
            }
            return null;
        }

        public async Task<ResponseDataDTO<string>> Login(LoginDTO loginDTO)
        {
            var url = $"{_appSetttings.Services.AuthApiUri}/api/Authentication/login";
            using (var client = new HttpClient())
            {
                try
                {
                    var jsonData = JsonConvert.SerializeObject(loginDTO);
                    var requestContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(url, requestContent);
                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError("Login Status = " + response.StatusCode);

                    }
                    var data = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<ResponseDataDTO<string>>(data);
                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError("Login ex url = " + url);
                    _logger.LogError($"Error: {ex.Message}");
                }
                finally
                {
                    client.Dispose();
                }
            }
            return null;

            
        }

        public async Task<ResponseDataDTO<List<UserDTO>>> Search(BaseSearchDTO model)
        {
            var url = $"{_appSetttings.Services.AuthApiUri}/api/User/search?Keyword={model.Keyword}&PageIndex={model.PageIndex}&PageSize={model.PageSize}";
            using (var client = new HttpClient())
            {
                try
                {
                  
                    var response = await client.GetAsync(url);
                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError("Search Status = " + response.StatusCode);

                    }
                    var data = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<ResponseDataDTO<List<UserDTO>>>(data);
                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError("Login ex url = " + url);
                    _logger.LogError($"Error: {ex.Message}");
                }
                finally
                {
                    client.Dispose();
                }
            }
            return null;
        }

        public async Task<ResponseDataDTO<bool>> Update(UpdateUserDTO model)
        {
            var url = $"{_appSetttings.Services.AuthApiUri}/api/User/update";
            using (var client = new HttpClient())
            {
                try
                {
                    var jsonData = JsonConvert.SerializeObject(model);
                    var requestContent = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(url, requestContent);
                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError("Update Status = " + response.StatusCode);

                    }
                    var data = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<ResponseDataDTO<bool>>(data);
                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError("Update ex url = " + url);
                    _logger.LogError($"Error: {ex.Message}");
                }
                finally
                {
                    client.Dispose();
                }
            }
            return null;
        }
    }
    
}
