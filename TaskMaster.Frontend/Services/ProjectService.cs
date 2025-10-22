using System.Net.Http;
using System.Net.Http.Json;
using TaskMaster.Frontend.Models;
using TaskMaster.Frontend.Constants;

namespace TaskMaster.Frontend.Services
{
    public class ProjectService
    {
        private readonly HttpClient _httpClient;

        public ProjectService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ProjectDto>?> GetAllProjects()
        {
            return await _httpClient.GetFromJsonAsync<List<ProjectDto>>(ApiConstants.ApiVersionPrefix + "Projects");
        }

        public async Task<ProjectDto?> GetProjectById(Guid id)
        {
            return await _httpClient.GetFromJsonAsync<ProjectDto>(ApiConstants.ApiVersionPrefix + $"Projects/{id}");
        }

        public async Task CreateProject(CreateProjectRequest project)
        {
            var response = await _httpClient.PostAsJsonAsync(ApiConstants.ApiVersionPrefix + "Projects", project);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateProject(Guid id, CreateProjectRequest project)
        {
            var response = await _httpClient.PutAsJsonAsync(ApiConstants.ApiVersionPrefix + $"Projects/{id}", project);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteProject(Guid id)
        {
            var response = await _httpClient.DeleteAsync(ApiConstants.ApiVersionPrefix + $"Projects/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}