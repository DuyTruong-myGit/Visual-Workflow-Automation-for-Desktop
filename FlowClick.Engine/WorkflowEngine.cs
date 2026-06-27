using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FlowClick.Core.Interfaces;
using FlowClick.Core.Models;
using Microsoft.Extensions.Logging;

namespace FlowClick.Engine
{
    public class WorkflowEngine : IWorkflowEngine
    {
        private readonly IInputSimulator _inputSimulator;
        private readonly ILogger<WorkflowEngine> _logger;
        private EngineStatus _status = EngineStatus.Idle;
        private readonly object _statusLock = new();
        private TaskCompletionSource? _pauseTcs;

        public EngineStatus Status
        {
            get => _status;
            private set
            {
                lock (_statusLock)
                {
                    if (_status != value)
                    {
                        _status = value;
                        StatusChanged?.Invoke(_status);
                    }
                }
            }
        }

        public event Action<EngineStatus>? StatusChanged;
        public event Action<string, string>? StepExecuting;
        public event Action<string, bool, string?>? StepCompleted;
        public event Action<string>? CodeCompleted;
        public event Action? WorkflowCompleted;

        public WorkflowEngine(IInputSimulator inputSimulator, ILogger<WorkflowEngine> logger)
        {
            _inputSimulator = inputSimulator;
            _logger = logger;
        }

        public async Task RunAsync(Profile profile, List<string> codes, CancellationToken cancellationToken)
        {
            lock (_statusLock)
            {
                if (Status != EngineStatus.Idle)
                {
                    throw new InvalidOperationException("Engine is not in Idle state.");
                }
                Status = EngineStatus.Running;
            }

            _logger.LogInformation("Starting workflow execution. Profile: {ProfileName}, Total Codes: {Count}", profile.Name, codes.Count);

            try
            {
                foreach (var code in codes)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    await WaitIfPausedAsync(cancellationToken);

                    _logger.LogInformation("Processing code: {Code}", code);

                    foreach (var step in profile.Steps)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        await WaitIfPausedAsync(cancellationToken);

                        if (!step.Enabled) continue;

                        StepExecuting?.Invoke(code, step.Name);

                        try
                        {
                            var stepContext = new ExecutionContext(code, _inputSimulator, _logger, cancellationToken);
                            await step.ExecuteAsync(stepContext);

                            StepCompleted?.Invoke(code, true, null);

                            if (step.DelayAfterMs > 0)
                            {
                                await Task.Delay(step.DelayAfterMs, cancellationToken);
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            throw;
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error executing step {StepName} for code {Code}", step.Name, code);
                            StepCompleted?.Invoke(code, false, ex.Message);
                            break; // Stop running further steps for this code on failure
                        }
                    }

                    CodeCompleted?.Invoke(code);
                }

                _logger.LogInformation("Workflow execution completed successfully.");
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Workflow execution cancelled by user.");
            }
            finally
            {
                Status = EngineStatus.Idle;
                WorkflowCompleted?.Invoke();
            }
        }

        public void Pause()
        {
            lock (_statusLock)
            {
                if (Status == EngineStatus.Running)
                {
                    _pauseTcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                    Status = EngineStatus.Paused;
                    _logger.LogInformation("Workflow execution paused.");
                }
            }
        }

        public void Resume()
        {
            lock (_statusLock)
            {
                if (Status == EngineStatus.Paused)
                {
                    Status = EngineStatus.Running;
                    _pauseTcs?.TrySetResult();
                    _pauseTcs = null;
                    _logger.LogInformation("Workflow execution resumed.");
                }
            }
        }

        private async Task WaitIfPausedAsync(CancellationToken cancellationToken)
        {
            Task? waitTask = null;
            lock (_statusLock)
            {
                if (Status == EngineStatus.Paused)
                {
                    waitTask = _pauseTcs?.Task;
                }
            }

            if (waitTask != null)
            {
                using (cancellationToken.Register(() => _pauseTcs?.TrySetCanceled()))
                {
                    try
                    {
                        await waitTask;
                    }
                    catch (TaskCanceledException)
                    {
                        // Cancellation handles normally in main loop throw check
                    }
                }
            }
        }
    }
}
