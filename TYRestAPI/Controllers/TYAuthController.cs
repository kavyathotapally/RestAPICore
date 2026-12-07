using Microsoft.AspNetCore.Mvc;
using TYRestAPI.Models;
using TYRestAPI.Services;


namespace TYRestAPI.Controllers
{
    [Route("api/Auth")]

    public class TYAuthController : TYControllerBase
    {
        private readonly TYAuthService tyAuthService;

        public TYAuthController(TYAuthService tyAuthService)
        {
            this.tyAuthService = tyAuthService;
        }


        [HttpPost]
        public async Task<string> Post([FromBody] TYAuthRequest request)
        {
            if (request.ClientId == 0 || string.IsNullOrEmpty(request.ClientSecret))
            {
                throw new Exception("Credentials can not be empty !");
            }

            var accessToken = await tyAuthService.AuthAsync(request.ClientId, request.ClientSecret, request.UserId);
            return accessToken ?? string.Empty;

        }




    }
}
