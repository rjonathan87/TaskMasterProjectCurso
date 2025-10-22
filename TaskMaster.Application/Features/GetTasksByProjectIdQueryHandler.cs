using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskMaster.Application.DTOs;
using TaskMaster.Application.Interfaces;

namespace TaskMaster.Application.Features
{
    public class GetTasksByProjectIdQueryHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetTasksByProjectIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TaskItemDto>> Handle(GetTasksByProjectIdQuery query)
        {
            var tasks = await _unitOfWork.TaskItems.GetAllAsync();
            var projectTasks = tasks.Where(t => t.ProjectId == query.ProjectId);
            return _mapper.Map<IEnumerable<TaskItemDto>>(projectTasks);
        }
    }
}