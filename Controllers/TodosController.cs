using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using kurniagaluh_todolist.Data;
using kurniagaluh_todolist.Models;

namespace kurniagaluh_todolist.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class TodosController : ControllerBase
    {
        private readonly ApiDbContext _context;

        public TodosController(ApiDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<Todo>> CreateTodo(TodoCreateDto todoDto)
        {
            if (string.IsNullOrEmpty(todoDto.Title))
                return BadRequest("Title tidak boleh kosong.");

            var todo = new Todo
            {
                Id = Guid.NewGuid(),
                Title = todoDto.Title,
                IsCompleted = false,
                CreatedAt = DateTime.Now
            };

            _context.Todos.Add(todo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTodoById), new { id = todo.Id }, todo);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Todo>>> GetAllTodos()
        {
            return await _context.Todos.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Todo>> GetTodoById(Guid id)
        {
            var todo = await _context.Todos.FindAsync(id);

            if (todo == null)
                return NotFound();

            return todo;
        }

        [HttpPut("{id}/complete")]
        public async Task<IActionResult> UpdateStatus(Guid id)
        {
            var todo = await _context.Todos.FindAsync(id);
            if (todo == null)
                return NotFound();

            todo.IsCompleted = true;
            await _context.SaveChangesAsync();

            return Ok(todo);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo(Guid id)
        {
            var todo = await _context.Todos.FindAsync(id);
            if (todo == null)
                return NotFound();

            _context.Todos.Remove(todo);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}