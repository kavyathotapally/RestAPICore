using AgentRestAPI.Controllers.BaseControllers;
using AgentRestAPI.Models;
using AgentRestAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace AgentRestAPI.Controllers
{
    [Route("agent/Auth")]
    public class AgentAuthController : AgentControllerBase
    {

        private readonly AgentAuthService _agentAuthService;

        public AgentAuthController(AgentAuthService agentAuthService)
        {
            _agentAuthService = agentAuthService;
        }

        [HttpPost]
        public async Task<AgentAuthResponse> Post([FromBody] AgentAuthRequest request)
        {
            return await _agentAuthService.AuthAsync(request.LoginId, request.Password, request.UserType, request.SubAgentId);
        }
    }
}
