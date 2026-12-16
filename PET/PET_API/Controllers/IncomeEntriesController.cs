using Microsoft.AspNetCore.Mvc;
using PET_Data.Interface;
using PET_Data.Models;

namespace PET_API.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class IncomeEntriesController : ControllerBase
    {
        private IIncomeEntryRepository _efRep;

        public IncomeEntriesController(IIncomeEntryRepository efIncomeEntryRepository)
        {
            this._efRep = efIncomeEntryRepository;
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute]Guid id)  // todo:=> dore: From Route
        {
            var res = await _efRep.DeleteAsync(id);

            if (res.Item1 == false)
            {
                return BadRequest(res.Item2);
            }
            else
            {
                return Ok(res.Item2);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Save(IncomeEntry incomeEntry)  // todo: dore:=> From Body
        {
            var res = await _efRep.SaveAsync(incomeEntry);

            if (res.Item1 == false)
            {
                return BadRequest(res.Item2);
            }
            else
            {
                return Ok(res.Item2);
            }
        }

        [HttpGet("{year}/{month}")]
        public async Task<IActionResult> Get([FromRoute]int year, [FromRoute]int month)
        {
            var res = await _efRep.GetAsync(year,month);

            if (res == null)
            {
                return BadRequest();
            }
            else
            {
                return Ok(res);
            }
        }

        public async Task<IActionResult> Get()
        {
            var res = await _efRep.GetAsync();

            if (res == null)
            {
                return BadRequest();
            }
            else
            {
                return Ok(res);
            }
        }
    }
}
