using AutoMapper;
using Microsoft.AspNetCore.Authorization; // Añadir este using
using Microsoft.AspNetCore.Mvc;
using TaskMaster.Application.DTOs;
using TaskMaster.Application.Features;
using TaskMaster.Domain.Entities;
using System.Security.Claims;

namespace TaskMaster.Presentation.Controllers
{
    /// <summary>
    /// Provides endpoints for managing projects, including creating new projects and retrieving project details.
    /// </summary>
    /// <remarks>This controller is part of the API version 1.0 and requires authentication.  It allows users
    /// to create new projects and retrieve project details by ID.</remarks>
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    // [Authorize] // Se deja comentado como en el lab 3
    public class ProjectsController : ControllerBase
    {
        private readonly CreateProjectCommandHandler _createProjectHandler;
        private readonly GetAllProjectsQueryHandler _getAllProjectsHandler;
        private readonly GetProjectByIdQueryHandler _getProjectByIdHandler;
        private readonly UpdateProjectCommandHandler _updateProjectHandler;
        private readonly GetTasksByProjectIdQueryHandler _getTasksByProjectIdHandler;
        private readonly CreateTaskCommandHandler _createTaskHandler;
        private readonly IMapper _mapper;

        public ProjectsController(CreateProjectCommandHandler createProjectHandler, GetAllProjectsQueryHandler getAllProjectsHandler, GetProjectByIdQueryHandler getProjectByIdHandler, UpdateProjectCommandHandler updateProjectHandler, GetTasksByProjectIdQueryHandler getTasksByProjectIdHandler, CreateTaskCommandHandler createTaskHandler, IMapper mapper)
        {
            _createProjectHandler = createProjectHandler;
            _getAllProjectsHandler = getAllProjectsHandler;
            _getProjectByIdHandler = getProjectByIdHandler;
            _mapper = mapper;
            _updateProjectHandler = updateProjectHandler;
            _getTasksByProjectIdHandler = getTasksByProjectIdHandler;
            _createTaskHandler = createTaskHandler;
        }

        /// <summary>
        /// Retrieves a list of all projects.
        /// </summary>
        /// <returns>A list of ProjectDto objects.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProjectDto>>> GetAll()
        {
            var projects = await _getAllProjectsHandler.Handle(new GetAllProjectsQuery());
            return Ok(projects);
        }

        /// <summary>
        /// Aquí podemos añadir un nuevo proyecto
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<ProjectDto>> Create([FromBody] CreateProjectRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User is not authenticated.");
            }

            var command = new CreateProjectCommand { Request = request, OwnerId = Guid.Parse(userId) };
            var project = await _createProjectHandler.Handle(command);
            var projectDto = _mapper.Map<ProjectDto>(project);
            return CreatedAtAction(nameof(GetById), new { id = project.Id, version = HttpContext.GetRequestedApiVersion()?.ToString() }, projectDto);
        }

        /// <summary>
        /// Updates an existing project.
        /// </summary>
        /// <param name="id">The ID of the project to update.</param>
        /// <param name="request">The update request containing new project data.</param>
        /// <returns>No content if successful, or NotFound if the project does not exist.</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] UpdateProjectRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var command = new UpdateProjectCommand { Id = id, Request = request };
            var result = await _updateProjectHandler.Handle(command);

            if (!result) return NotFound();

            return NoContent();
        }

        /// <summary>
        /// Creates a new task for a specific project.
        /// </summary>
        /// <param name="projectId">The ID of the project to which the task will be added.</param>
        /// <param name="request">The request containing the task details.</param>
        /// <returns>The created TaskItemDto.</returns>
        [HttpPost("{projectId}/Tasks")]
        public async Task<ActionResult<TaskItemDto>> CreateTaskForProject(Guid projectId, [FromBody] CreateTaskRequest request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            request.ProjectId = projectId; // Ensure the ProjectId is set from the route
            var task = await _createTaskHandler.Handle(request);
            var taskDto = _mapper.Map<TaskItemDto>(task);
            return CreatedAtAction(nameof(GetTasksByProjectId), new { projectId = projectId, id = task.Id, version = HttpContext.GetRequestedApiVersion()?.ToString() }, taskDto);
        }

        /// <summary>
        /// Retrieves all tasks for a specific project.
        /// </summary>
        /// <param name="projectId">The ID of the project.</param>
        /// <returns>A list of TaskItemDto objects.</returns>
        [HttpGet("{projectId}/Tasks")]
        public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetTasksByProjectId(Guid projectId)
        {
            var query = new GetTasksByProjectIdQuery { ProjectId = projectId };
            var tasks = await _getTasksByProjectIdHandler.Handle(query);
            return Ok(tasks);
        }

        /// <summary>
        /// Retrieves a project by its ID.
        /// </summary>
        /// <param name="id">The ID of the project to retrieve.</param>
        /// <returns>The ProjectDto object if found, otherwise NotFound.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectDto>> GetById(Guid id)
        {
            var projectDto = await _getProjectByIdHandler.Handle(new GetProjectByIdQuery { Id = id });
            if (projectDto == null) return NotFound();
            return Ok(projectDto);
        }
    }
}
