using AutoMapper;
using System;
using System.Threading.Tasks;
using TaskMaster.Application.DTOs;
using TaskMaster.Application.Interfaces;

namespace TaskMaster.Application.Features
{
    public class GetProjectByIdQueryHandler
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetProjectByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ProjectDto?> Handle(GetProjectByIdQuery query)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(query.Id);
            return _mapper.Map<ProjectDto>(project);
        }
    }
}
