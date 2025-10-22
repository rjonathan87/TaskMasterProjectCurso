using System;
using TaskMaster.Application.DTOs;

namespace TaskMaster.Application.Features
{
    public class UpdateProjectCommand
    {
        public Guid Id { get; set; }
        public UpdateProjectRequest Request { get; set; }
    }
}
