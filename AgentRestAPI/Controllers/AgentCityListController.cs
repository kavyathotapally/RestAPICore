using AgentRestAPI.Entities;
using AgentRestAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace AgentRestAPI.Controllers
{
    [Route("agent/CityList")]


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
