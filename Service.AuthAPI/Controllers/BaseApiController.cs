using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Npgsql.Replication.PgOutput.Messages;
using Service.AuthAPI.Core.Constants;
using Service.AuthAPI.DTO;

namespace Service.AuthAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        public BaseApiController()
        {
            
        }
        public async Task<ResponseDataDTO<T>> HandleException<T>(Task<T> task)
        {
            try
            {
                var data = await task;
                return new ResponseDataDTO<T> { Success = true, Data = data };
            }
            catch (ApplicationException ex)
            {
                return new ResponseDataDTO<T> { Success=false,Message=ex.Message };
            }catch(Exception ex)
            {
                return new ResponseDataDTO<T> { Success = false, Message = MessageConstant.ERROR_FOUND };
            }
        }
    }
}
