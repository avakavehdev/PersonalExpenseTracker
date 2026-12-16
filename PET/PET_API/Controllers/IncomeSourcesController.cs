using Microsoft.AspNetCore.Mvc;
using PET_Data.Interface;
using PET_Data.Models;

namespace PET_API.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class IncomeSourcesController : ControllerBase
    {
        IIncomeSourceRepository _efRep;
        public IncomeSourcesController(IIncomeSourceRepository efRep)
        {
            _efRep = efRep;
        }

        [HttpPost]
        public async Task<IActionResult> Save(IncomeSource incomeSource) //From Body
        {
           (bool isSaved,string message ) = await _efRep.Save(incomeSource);

            if(isSaved)
                return Ok(message);
            else 
                return BadRequest(message);
        }

        public async Task<IActionResult> GetAsync()  // remove async
        {
            List<IncomeSource> incomeSources =await _efRep.GetAsync();
            if (incomeSources != null)
                return Ok(incomeSources);
            else
                return BadRequest();
        }
    }
}
