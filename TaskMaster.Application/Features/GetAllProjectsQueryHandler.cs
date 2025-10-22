using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskMaster.Application.DTOs;
using TaskMaster.Application.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;

namespace TaskMaster.Application.Features
{
    public class GetAllProjectsQueryHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private readonly ILogger<GetAllProjectsQueryHandler> _logger;

        public GetAllProjectsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IMemoryCache cache, ILogger<GetAllProjectsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cache = cache;
            _logger = logger;
        }

        public async Task<IEnumerable<ProjectDto>> Handle(GetAllProjectsQuery query)
        {
            const string cacheKey = "AllProjectsCacheKey";

            if (_cache.TryGetValue(cacheKey, out IEnumerable<ProjectDto>? cachedProjects) && cachedProjects != null)
            {
                _logger.LogInformation("Project data obtained from cache.");
                return cachedProjects;
            }

            _logger.LogInformation("Project data not found in cache. Obtaining from database.");
            try
            {
                var projects = await _unitOfWork.Projects.GetAllAsync();
                var projectsDto = _mapper.Map<IEnumerable<ProjectDto>>(projects);

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(2));

                _cache.Set(cacheKey, projectsDto, cacheOptions);

                return projectsDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obtaining project data from the database.");
                throw; // Re-throw the exception to propagate it up the call stack
            }
        }
    }
}
