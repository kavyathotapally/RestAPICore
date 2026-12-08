using AgentRestAPI.Entities;
using AgentRestAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgentRestAPI.Controllers
{
    [Route("agent/CityList")]
    [Authorize]

    public class AgentCityListController
    {
        private readonly AgentCityService agentCityService;

        public AgentCityListController(AgentCityService cityAgentService)
        {
            this.agentCityService = cityAgentService;
        }

        [HttpGet]
        public async Task<CityListResponse> GetCityListAsync()
        {

            return await agentCityService.GetAgentCityListResponse();
        }




    }


}
