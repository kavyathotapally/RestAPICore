using Microsoft.AspNetCore.Mvc;
using OTARestAPI.Controllers.BaseControllers;
using OTARestAPI.Models;
using OTARestAPI.Services;

namespace OTARestAPI.Controllers
{
    [Route("ota/Auth")]
    public class OTAAuthController : OTAControllerBase
    {

        private readonly OTAAuthService otaAuthService;

        public OTAAuthController(OTAAuthService otaAuthService)
        {
            this.otaAuthService = otaAuthService;
        }


        [HttpPost]
        public async Task<string> Post([FromBody] OTAAuthRequest request)
        {
            if (request.ClientId == 0 || string.IsNullOrEmpty(request.ClientSecret))
            {
                throw new Exception("Credentials can not be empty !");
            }

            var accessToken = await otaAuthService.AuthAsync(request.ClientId, request.ClientSecret, request.UserId);
            return accessToken ?? string.Empty;

        }
    }
}
