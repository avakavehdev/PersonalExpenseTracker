using Microsoft.AspNetCore.Mvc;
using PET_Data.Interface;
using PET_Data.Models;

namespace PET_API.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class CategoriesController : ControllerBase  //API - Server
    {
        //Controller ba EFCore ertebat dare
        //Server ke be khodesh rewuest nemifreste. fght mostaghim be database vasle.
        IExpenseCategoryRepository _efRep;
        public CategoriesController(IExpenseCategoryRepository efRep) //Controller dige be dbContext dastresi nadare!
        {
            _efRep = efRep;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Find([FromRoute] Guid id)
        {
            ExpenseCategory? category = await _efRep.Find(id);

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        [HttpGet]
        public async Task<IActionResult> Get() 
        {
            List<ExpenseCategory> categories = await _efRep.Get();
            if(categories == null)
            {
                return Problem();
            }
            return Ok(categories);
        }

        [HttpPost]
        public async Task<IActionResult> Save(ExpenseCategory categoryEntry)
        {
            // ===Check===
            ExpenseCategory? categoryDB = await _efRep.Find(categoryEntry.Id);

            (bool?, string) result;

            // ===Save===
            if (categoryDB is null)
            {
                result = await _efRep.Save(categoryEntry);
            }
            // ===Update===
            else
            {
                result = await _efRep.Update(categoryEntry);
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
