using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OTARestAPI.Controllers.BaseControllers
{


    [Route("api")]
    public abstract class OTAControllerBase : ControllerBase
    {
    }


}
