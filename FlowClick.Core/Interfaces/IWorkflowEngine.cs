using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FlowClick.Core.Models;

namespace FlowClick.Core.Interfaces
{
    public enum EngineStatus
    {
        Idle,
        Running,
        Paused,
        Stopping
    }

    public interface IWorkflowEngine
    {
        EngineStatus Status { get; }
        event Action<EngineStatus>? StatusChanged;
        event Action<string, string>? StepExecuting; // code, step name
        event Action<string, bool, string?>? StepCompleted; // code, success, error message
        event Action<string>? CodeCompleted; // completed code
        event Action? WorkflowCompleted;

        Task RunAsync(Profile profile, List<string> codes, CancellationToken cancellationToken);
        void Pause();
        void Resume();
    }
}
