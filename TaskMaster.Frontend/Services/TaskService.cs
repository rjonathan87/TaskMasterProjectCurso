using System.Net.Http;
using System.Net.Http.Json;
using TaskMaster.Frontend.Models;
using TaskMaster.Frontend.Constants;

namespace TaskMaster.Frontend.Services
{
    public class TaskService
    {
        private readonly HttpClient _httpClient;

        public TaskService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<TaskItemDto>?> GetTasksByProjectId(Guid projectId)
        {
            return await _httpClient.GetFromJsonAsync<List<TaskItemDto>>(ApiConstants.ApiVersionPrefix + $"Tasks/Projects/{projectId}/Tasks");
        }

        public async Task<TaskItemDto?> GetTaskById(Guid projectId, Guid taskId)
        {
            return await _httpClient.GetFromJsonAsync<TaskItemDto>(ApiConstants.ApiVersionPrefix + $"Tasks/Projects/{projectId}/Tasks/{taskId}");
        }

        public async Task CreateTask(CreateTaskRequest task)
        {
            var response = await _httpClient.PostAsJsonAsync(ApiConstants.ApiVersionPrefix + $"Tasks/Projects/{task.ProjectId}/Tasks", task);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateTask(Guid projectId, Guid taskId, UpdateTaskRequest task)
        {
            var response = await _httpClient.PutAsJsonAsync(ApiConstants.ApiVersionPrefix + $"Tasks/Projects/{projectId}/Tasks/{taskId}", task);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteTask(Guid projectId, Guid taskId)
        {
            var response = await _httpClient.DeleteAsync(ApiConstants.ApiVersionPrefix + $"Tasks/Projects/{projectId}/Tasks/{taskId}");
            response.EnsureSuccessStatusCode();
        }
    }
}