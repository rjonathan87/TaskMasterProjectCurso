using System;
using System.Collections.Generic;
using TaskMaster.Application.DTOs;

namespace TaskMaster.Application.Features
{
    public class GetTasksByProjectIdQuery
    {
        public Guid ProjectId { get; set; }
    }
}