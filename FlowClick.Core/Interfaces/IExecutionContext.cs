using System.Threading;
using Microsoft.Extensions.Logging;

namespace FlowClick.Core.Interfaces
{
    public interface IExecutionContext
    {
        string CurrentCode { get; }
        ILogger Logger { get; }
        CancellationToken CancellationToken { get; }
        IInputSimulator InputSimulator { get; }
    }
}
