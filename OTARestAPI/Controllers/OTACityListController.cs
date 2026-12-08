using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OTARestAPI.Controllers.BaseControllers;
using OTARestAPI.Entities;
using OTARestAPI.Services;


namespace OTARestAPI.Controllers
{

    [Route("ota/CityList")]
    [Authorize]
    public class OTACityListController : OTAControllerBase
    {

        private readonly OTACityService _otaCityService;

        public OTACityListController(OTACityService otaCityService)
        {

            this._otaCityService = otaCityService;

        }

        [HttpGet]

        public async Task<CityListResponse> GetCitiesAsync()
        {

            return await _otaCityService.GetOTACityDetailsAsync();


        }

    }
}
