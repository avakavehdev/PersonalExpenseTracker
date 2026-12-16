using Microsoft.AspNetCore.Mvc;
using PET_Data.Interface;
using PET_Data.Models;

namespace PET_API.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class ExpenseRowsController :ControllerBase  //API - Server
    {
        //Controller ba EFCore ertebat dare
        //Server ke be khodesh rewuest nemifreste. fght mostaghim be database vasle.
        IExpenseRowRepository _efRep;
        public ExpenseRowsController(IExpenseRowRepository efRep) //Controller dige be dbContext dastresi nadare!
        {
            _efRep = efRep;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Find([FromRoute] Guid id)
        {
            ExpenseRow? row = await _efRep.Find(id);

            if (row == null)
            {
                return NotFound();
            }

            return Ok(row);
        }

        [HttpGet("{date}")]
        public async Task<IActionResult> Get([FromRoute] DateTime date) 
        {
            List<ExpenseRow> rows = await _efRep.Get(date);
            if(rows == null)
            {
                return Problem();
            }
            return Ok(rows);
        }

        [HttpPost]
        public async Task<IActionResult> Save(ExpenseRow rowEntry)
        {
            // ===Check===
            ExpenseRow? rowDB = await _efRep.Find(rowEntry.Id);

            (bool?, string) result;

            // ===Save===
            if (rowDB is null)
            {
                result = await _efRep.Save(rowEntry);
            }
            // ===Update===
            else
            {
                result = await _efRep.Update(rowEntry);
            }

            // ===Successful response if the database operation succeeded===
            if (result.Item1 is true)
            {
                return Ok(result.Item2);
            }

            // ===Error response if the database operation failed===
            return Problem(result.Item2);
        }
    }
}

// Database => EFExpenseRepository => ExpensesController => RestExpenseRepository => WPF

//Rest fght dar client ha mani dare, ke request befreste be api (Client request mifreste be api)
//Tu api mostaghim ef va dastresi be db mohem e
