using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using models.Dtos.TaskDtos;
using System.Security.Claims;
using WebApplication1.services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        public readonly TaskService _taskService;
        public TaskController(TaskService TaskService)
        {
            _taskService = TaskService;
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<List<TaskItemDto>>> AddTasksToDB([FromBody] TaskListDto dto, CancellationToken cancellationToken)
        {
            var userIdVal = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Guid.TryParse(userIdVal, out var userId))
            {
                return Ok(await _taskService.AddTask(dto, userId, cancellationToken));
            }
            return Unauthorized();
        }
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<List<TaskItemDto>>> GetInCompleteTasksFromDB(CancellationToken cancellationToken)
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdValue, out var userId))
                return Unauthorized();
            return Ok(await _taskService.RetrieveInCompleteTasks(userId, cancellationToken));
        }
        [HttpGet("{skip}, {take}")]
        [Authorize]
        public async Task<ActionResult<TaskElementDto>> GetSomecompletedTask(int skip, int take, CancellationToken cancellationToken)
        {
            if (skip < 0 || take is < 1 or > 100)
                return BadRequest("skip must be non-negative and take must be between 1 and 100.");
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdValue, out var userId))
                return Unauthorized();
            return Ok(await _taskService.RetrieveSomeCompletedTasks(userId, skip, take, cancellationToken));
        }
        [HttpPut("{id:guid}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EditGoal(Guid id, [FromBody] EditGoalDto dto, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
                return Unauthorized();

            return await _taskService.EditGoalAsync(userId, id, dto.Text, cancellationToken)
                ? NoContent()
                : NotFound();
        }

        [HttpDelete("{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteTaskFromDB(Guid id)
        {
            var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdValue == null)
                return Unauthorized();

            if (!Guid.TryParse(userIdValue, out var userId))
                return Unauthorized();

            var deleted = await _taskService.DeleteTask(userId, id, HttpContext.RequestAborted);

            if (deleted.DeletedCount==0)
                return NotFound();

            return NoContent();
        }
        [HttpPatch]
        [Authorize]
        public async Task<ActionResult<int>> markTaskAsCompleted([FromBody] TasksIdDto dto, CancellationToken cancellationToken)
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdValue, out var userId))
                return Unauthorized();
            return Ok(await _taskService.UpdateTask(dto, userId, cancellationToken));

        }
     }
}
