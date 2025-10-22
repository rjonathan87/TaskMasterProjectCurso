using AutoMapper;
using Microsoft.AspNetCore.Authorization; // Añadir este using
using Microsoft.AspNetCore.Mvc;
using TaskMaster.Application.DTOs;
using TaskMaster.Application.Features;

namespace TaskMaster.Presentation.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    //[Authorize] // Se deja comentado como en el lab 3
    public class TasksController : ControllerBase
    {
        private readonly CreateTaskCommandHandler _createTaskHandler;
        private readonly GetTaskByIdQueryHandler _getTaskByIdHandler;
        private readonly UpdateTaskCommandHandler _updateTaskHandler;
        private readonly DeleteTaskCommandHandler _deleteTaskHandler;
        private readonly GetAllTasksQueryHandler _getAllTasksHandler;
        private readonly GetTasksByProjectIdQueryHandler _getTasksByProjectIdHandler;
        private readonly IMapper _mapper; // Mapper aún es necesario para el Create

        public TasksController(
            CreateTaskCommandHandler createTaskHandler,
            GetTaskByIdQueryHandler getTaskByIdHandler,
            UpdateTaskCommandHandler updateTaskHandler,
            DeleteTaskCommandHandler deleteTaskHandler,
            GetAllTasksQueryHandler getAllTasksHandler,
            GetTasksByProjectIdQueryHandler getTasksByProjectIdHandler,
            IMapper mapper)
        {
            _createTaskHandler = createTaskHandler;
            _getTaskByIdHandler = getTaskByIdHandler;
            _updateTaskHandler = updateTaskHandler;
            _deleteTaskHandler = deleteTaskHandler;
            _getAllTasksHandler = getAllTasksHandler;
            _getTasksByProjectIdHandler = getTasksByProjectIdHandler;
            _mapper = mapper;
        }

        [HttpPost("Projects/{projectId}/Tasks")]
        public async Task<ActionResult<TaskItemDto>> CreateTaskForProject(Guid projectId, [FromBody] CreateTaskRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            request.ProjectId = projectId; // Ensure the ProjectId is set from the route
            var task = await _createTaskHandler.Handle(request);
            var taskDto = _mapper.Map<TaskItemDto>(task);
            return CreatedAtAction(nameof(GetTaskByProjectIdAndTaskId), new { projectId = projectId, id = task.Id, version = HttpContext.GetRequestedApiVersion()?.ToString() }, taskDto);
        }

        [HttpGet("Projects/{projectId}/Tasks")]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetTasksByProjectId(Guid projectId)
        {
            var query = new GetTasksByProjectIdQuery { ProjectId = projectId };
            var tasks = await _getTasksByProjectIdHandler.Handle(query);
            return Ok(tasks);
        }

        [HttpGet("Projects/{projectId}/Tasks/{id}")]
        public async Task<ActionResult<TaskItemDto>> GetTaskByProjectIdAndTaskId(Guid projectId, Guid id)
        {
            if (!User.Identity.IsAuthenticated)
            {
                // Log unauthenticated access attempt
                Console.WriteLine($"Unauthenticated access attempt to task {id} for project {projectId}");
                return Unauthorized();
            }

            // Log authenticated user's claims
            Console.WriteLine($"Authenticated access to task {id} for project {projectId}. User: {User.Identity.Name}");
            foreach (var claim in User.Claims)
            {
                Console.WriteLine($"  Claim Type: {claim.Type}, Claim Value: {claim.Value}");
            }

            var taskDto = await _getTaskByIdHandler.Handle(new GetTaskByIdQuery { Id = id });
            if (taskDto == null || taskDto.ProjectId != projectId) return NotFound();
            return Ok(taskDto);
        }

        [HttpPut("Projects/{projectId}/Tasks/{id}")]
        public async Task<ActionResult> UpdateTaskForProject(Guid projectId, Guid id, [FromBody] UpdateTaskRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Ensure the ProjectId in the request matches the route projectId
            if (request.ProjectId != projectId) return BadRequest("Project ID in request body must match route Project ID.");

            var result = await _updateTaskHandler.Handle(id, request);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpDelete("Projects/{projectId}/Tasks/{id}")]
        public async Task<ActionResult> DeleteTaskForProject(Guid projectId, Guid id)
        {
            // First, verify the task belongs to the project
            var taskDto = await _getTaskByIdHandler.Handle(new GetTaskByIdQuery { Id = id });
            if (taskDto == null || taskDto.ProjectId != projectId) return NotFound();

            var result = await _deleteTaskHandler.Handle(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetAll()
        {
            var tasks = await _getAllTasksHandler.Handle(new GetAllTasksQuery());
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskItemDto>> GetById(Guid id)
        {
            var taskDto = await _getTaskByIdHandler.Handle(new GetTaskByIdQuery { Id = id });
            if (taskDto == null) return NotFound();
            return Ok(taskDto);
        }

        [HttpPost]
        public async Task<ActionResult<TaskItemDto>> Create([FromBody] CreateTaskRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var task = await _createTaskHandler.Handle(request);
            var taskDto = _mapper.Map<TaskItemDto>(task);
            return CreatedAtAction(nameof(GetById), new { id = task.Id, version = HttpContext.GetRequestedApiVersion()?.ToString() }, taskDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] UpdateTaskRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _updateTaskHandler.Handle(id, request);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var result = await _deleteTaskHandler.Handle(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}