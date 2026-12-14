using Business.Abstract;
using Core.Entities.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {

        IBookService _bookService;

        public BooksController(IBookService _bookService)
        {
            this._bookService = _bookService;
        }

        [HttpGet("getall")]
        public IActionResult GetAll()
        {
            Thread.Sleep(1000);

            var result = _bookService.GetAll();
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);  
        }

        [HttpGet("getbyid")]
        public IActionResult GetById(int id)
        {
            var result = _bookService.GetById(id);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("getbycategory")]

        public IActionResult GetByCategory(int categoryId)
        {
            var result = _bookService.GetAllByCategoryId(categoryId);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("getbybookdetails")]

        public IActionResult GetBookDetails(int categoryId)
        {
            var result = _bookService.GetBookDetails(categoryId);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("add")]
        
        public IActionResult Add(Book book)
        {
            var result = _bookService.Add(book);
            if(result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("update")]
        public IActionResult Update(Book book)
        {
            var result = _bookService.Update(book);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);

        }

        //[HttpPost("delete")]
        //public IActionResult Delete(Book book)
        //{
        //    var result = _bookService.Delete(book);
        //    if (result.Success)
        //    {
        //        return Ok(result);
        //    }
        //    return BadRequest(result);
        //}
        //*********Bu Method şu anlık kapalı. Yanlış bir işlem yapmamak için kapattım. İlerleyen zamanlarda açılacak.*********
    }
}
