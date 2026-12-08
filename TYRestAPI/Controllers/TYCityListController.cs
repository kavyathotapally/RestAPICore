
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TYRestAPI.Entities;
using TYRestAPI.Services;

namespace TYRestAPI.Controllers
{
    [Route("api/CityList")]
    [Authorize]
    public class TYCityListController : TYControllerBase
    {
        private readonly TYCityService tYCityService;

        public TYCityListController(TYCityService tYCityService)
        {
            this.tYCityService = tYCityService;

        }

        [HttpGet]
        public async Task<CityListResponse> GetCitiesAsync()
        {

            return await tYCityService.GetTYCityDetailsAsync();

        }

    }
}
