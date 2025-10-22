using System;
using System.Threading.Tasks;
using TaskMaster.Application.DTOs;
using TaskMaster.Application.Interfaces;
using TaskMaster.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace TaskMaster.Application.Features
{
    public class UpdateProjectCommandHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMemoryCache _cache;

        public UpdateProjectCommandHandler(IUnitOfWork unitOfWork, IMemoryCache cache)
        {
            _unitOfWork = unitOfWork;
            _cache = cache;
        }

        public async Task<bool> Handle(UpdateProjectCommand command)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(command.Id);
            if (project == null) return false;

            project.Name = command.Request.Name;
            project.Description = command.Request.Description;

            _unitOfWork.Projects.Update(project);
            await _unitOfWork.CompleteAsync();
            _cache.Remove("AllProjectsCacheKey"); // Invalidate the cache
            return true;
        }
    }
}
