using Microsoft.AspNetCore.Mvc;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    
    public class TasksController : ControllerBase
    {
        private static List<Models.Task> _tasks = new List<Models.Task>();
        private static int _nextId = 1;
        [HttpPost]
        public ActionResult<Models.Task> Create(Models.Task task)
        {
            task.Id = _nextId++;
            task.CreatedAt = DateTime.Now;

            _tasks.Add(task);

            return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
        }
        [HttpGet]
        public ActionResult<List<Models.Task>> GetAll()
        {
            return Ok(_tasks);
        }
    }
    
}
