using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;

namespace IATSE.EventContacts.Services.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ServiceController : ControllerBase
    {
        [HttpGet("version")]
        [EnableQuery(MaxExpansionDepth = 5)]
        public ActionResult<String> Version()
        {

            return Ok("2.0.15.1");


        }
    }
}
