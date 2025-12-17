using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace my_aspnetcore_backend.Controllers
{
    [ApiController]
    [Route("api/todo")]
    public class TodoController : ControllerBase
    {
        [HttpGet("{id}")]
        public IActionResult GetAllTodos()
        {
            return Ok(new[] { " Buy milk", "Learn ASP.NET" });
        }

        [HttpPost]
        public IActionResult CreateTodo([FromBody] string todo)
        {
            return Ok($"Created: {todo}");
        }

        [HttpPatch("{id}")]
        public IActionResult UpdateTodo()
        {
            return Ok("Successfully updated todo");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTodo()
        {
            return Ok("Successfully updated todo");
        }
    }
}
