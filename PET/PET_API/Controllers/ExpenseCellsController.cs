using Microsoft.AspNetCore.Mvc;
using PET_Data.Interface;
using PET_Data.Models;

namespace PET_API.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class ExpenseCellsController :ControllerBase  //API - Server
    {
        //Controller ba EFCore ertebat dare
        //Server ke be khodesh rewuest nemifreste. fght mostaghim be database vasle.
        IExpenseCellRepository _efRep;
        public ExpenseCellsController(IExpenseCellRepository efRep) //Controller dige be dbContext dastresi nadare!
        {
            _efRep = efRep;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Find([FromRoute] Guid id)
        {
            ExpenseCell? cell = await _efRep.Find(id);

            if (cell == null)
            {
                return NotFound();
            }

            return Ok(cell);
        }

        [HttpGet("{date}")]
        public async Task<IActionResult> Get([FromRoute] DateTime date) 
        {
            List<ExpenseCell> cells = await _efRep.Get(date);
            if(cells == null)
            {
                return Problem();
            }
            return Ok(cells);
        }

        [HttpPost]
        public async Task<IActionResult> Save(ExpenseCell cell)
        {
            // ===Check===
            ExpenseCell? cellDB = await _efRep.Find(cell.Id);

            (bool?, string) result;

            // ===Save===
            if (cellDB is null)
            {
                result = await _efRep.Save(cell);
            }
            // ===Update===
            else
            {
                result = await _efRep.Update(cell);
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
