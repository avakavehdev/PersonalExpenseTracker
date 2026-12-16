using Microsoft.AspNetCore.Mvc;
using PET_Data.Interface;
using PET_Data.Models.MonthDescription;

namespace PET_API.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class MonthDescriptionsController : ControllerBase
    {
        IMonthDescriptionRepository _efRep;

        public MonthDescriptionsController(IMonthDescriptionRepository efRep)
        {
            _efRep = efRep;
        }

        [HttpGet("{date}")]
        public async Task<IActionResult> Get([FromRoute] DateTime date)
        {
            MonthDescription? md = await _efRep.Get(date);
            return Ok(md);
        }

        [HttpPost]
        public async Task<IActionResult> SaveUpdate(MonthDescription monthDescription)
        {
            bool status = await _efRep.SaveUpdate(monthDescription);

            if (status)
            {
                return Ok();
            }
            else
            {
                return BadRequest();
            }
        }
    }
}

// Postman: 

// useful for sending requests directly to the API while debugging the controller with breakpoints and F10.
//
// Since our API is published to IIS, requests sent to the IIS address are handled by the published version.
// Therefore, our Visual Studio breakpoints will not normally be hit.
//
// To debug the API line by line, we should run the API project directly from Visual Studio
// and send the request to the localhost address and port shown when the API starts.
//
// We can use Postman to send the request to that localhost URL.
// If we use the IIS IP and port instead, the request will go to the published API in IIS.
