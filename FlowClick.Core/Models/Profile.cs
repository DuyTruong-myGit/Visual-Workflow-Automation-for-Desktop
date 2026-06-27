using System.Collections.Generic;
using FlowClick.Core.Steps;

namespace FlowClick.Core.Models
{
    public class Profile
    {
        public string Name { get; set; } = "Default Profile";
        public string Description { get; set; } = "Default automation profile";
        public List<WorkflowStep> Steps { get; set; } = new();
    }
}
