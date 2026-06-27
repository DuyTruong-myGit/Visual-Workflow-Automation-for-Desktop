using System.Threading;
using Microsoft.Extensions.Logging;
using FlowClick.Core.Interfaces;

namespace FlowClick.Engine
{
    public class ExecutionContext : IExecutionContext
    {
        public string CurrentCode { get; }
        public ILogger Logger { get; }
        public CancellationToken CancellationToken { get; }
        public IInputSimulator InputSimulator { get; }

        public ExecutionContext(string currentCode, IInputSimulator inputSimulator, ILogger logger, CancellationToken cancellationToken)
        {
            CurrentCode = currentCode;
            InputSimulator = inputSimulator;
            Logger = logger;
            CancellationToken = cancellationToken;
        }
    }
}
