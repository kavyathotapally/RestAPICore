using Microsoft.AspNetCore.Mvc;

namespace AgentRestAPI.Controllers.BaseControllers
{
    [Route("agent/[controller]")]
    [ApiController]
    public class AgentControllerBase : ControllerBase
    {
    }
}
