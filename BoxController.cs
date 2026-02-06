using Microsoft.AspNetCore.Mvc;
using MatrixApi.Models;
using MatrixApi.Services;

namespace MatrixApi.Controllers
{
    [ApiController] 
    [Route("api/[controller]")]
    public class BoxController : ControllerBase
    {
        private readonly BoxService _service;
        public BoxController(BoxService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult CreateBox([FromQuery] int rows, [FromQuery] int columns)
        {
            _service.CreateBox(rows, columns);
            return Ok($"Box created with {rows} rows and {columns} columns.");
        }

        [HttpGet]
        public IActionResult GetBox()
        {
            if (_service.GetBoxAsJagged() == null)
            {
                return Ok("Not found");
            }
            return Ok(_service.GetBoxAsJagged());
        }

        [HttpPut]
        public IActionResult DropItem([FromQuery] char type, [FromQuery] int column)
        {   
            type=char.ToUpper(type);
            if (type != 'A' && type != 'B')
            {
                return BadRequest("Invalid type.");
            }
            bool success = _service.DropItem(type, column);
            if (!success)
                return BadRequest("Cannot drop item. Either column is full or box is full.");
           
            return Ok($"Item '{type}' dropper in column {column}.");
        }
        [HttpDelete]
        public IActionResult DeleteBox()
        {
            _service.CreateBox(0, 0);
            return Ok("Box has been reset");
        }
    }
}
