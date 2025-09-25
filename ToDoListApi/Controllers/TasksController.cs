using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoListApi.DataAccessLayer;
using ToDoListApi.Models;

namespace ToDoListApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<TaskItem>>> GetAllTasks()
        {
            var Tasks = await _context.TaskItems.ToListAsync();
            return Ok(Tasks);
        }
        [HttpGet("{id:int}")]

        public async Task<ActionResult<TaskItem>> GetTaskById(int id)
        {
            var Task = await _context.TaskItems.FirstOrDefaultAsync(x => x.Id == id);
            if (Task == null)
                return NotFound();
            return Ok(Task);
        }
        [HttpPost]
        public async Task<ActionResult<TaskItem>> CreateTask(TaskItem task)
        {
            _context.TaskItems.Add(task);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, task);

        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateTask(int id, TaskItem UpdatedTask)
        {
            if (id != UpdatedTask.Id)
                return BadRequest();
            var task = await _context.TaskItems.FirstOrDefaultAsync(t => t.Id == id);
            if (task == null)
                return NotFound();

            task.Title = UpdatedTask.Title;
            task.Description = UpdatedTask.Description;
            //task.CreatedAt = UpdatedTask.CreatedAt;
            task.IsCompleted = UpdatedTask.IsCompleted;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var task = await _context.TaskItems.FindAsync(id);
            if (task == null) return NotFound();

            _context.TaskItems.Remove(task);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        //جزء البحث علي الاقل كلمه موجوده باستخدام contain
        [HttpGet("Search")]
        public async Task<ActionResult<List<TaskItem>>> SearchTasks([FromQuery] string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return BadRequest("Title parameter is Required");
            var tasks = await _context.TaskItems.Where(t => t.Title.Contains(title)).ToListAsync();
            return Ok(tasks);
        }
        [HttpGet("TaskFilter")]
        public async Task<ActionResult<List<TaskItem>>> TasksFilter([FromQuery] bool isCompleted)
        {
            var tasks = await _context.TaskItems.Where(t => t.IsCompleted == isCompleted).ToListAsync();
            return Ok(tasks);
        }
        [HttpGet("Pagination")]

        public async Task<ActionResult<List<TaskItem>>> PagedTasks(
            [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 5)
        {
            if (pageNumber <= 0 || pageSize <= 0)
                return BadRequest("Page Number And Page Size Must be more Than 0 ");
            var tasks = await _context.TaskItems.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return Ok(tasks);

        }


    }




}
