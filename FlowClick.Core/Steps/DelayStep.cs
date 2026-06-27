using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using FlowClick.Core.Interfaces;

namespace FlowClick.Core.Steps
{
    public class DelayStep : WorkflowStep
    {
        private static readonly Random _random = new();

        private bool _isRandom;
        private int _delayMs = 1000;
        private int _minDelayMs = 500;
        private int _maxDelayMs = 1500;

        public bool IsRandom
        {
            get => _isRandom;
            set => SetField(ref _isRandom, value);
        }

        public int DelayMs
        {
            get => _delayMs;
            set => SetField(ref _delayMs, value);
        }

        public int MinDelayMs
        {
            get => _minDelayMs;
            set => SetField(ref _minDelayMs, value);
        }

        public int MaxDelayMs
        {
            get => _maxDelayMs;
            set => SetField(ref _maxDelayMs, value);
        }

        public override async Task ExecuteAsync(IExecutionContext context)
        {
            if (!Enabled) return;

            int actualDelay = DelayMs;
            if (IsRandom)
            {
                actualDelay = _random.Next(MinDelayMs, MaxDelayMs + 1);
                context.Logger.LogInformation("Executing DelayStep: {Name} (Random delay: {actualDelay}ms in range [{MinDelayMs}-{MaxDelayMs}])", Name, actualDelay, MinDelayMs, MaxDelayMs);
            }
            else
            {
                context.Logger.LogInformation("Executing DelayStep: {Name} (Static delay: {actualDelay}ms)", Name, actualDelay);
            }

            if (actualDelay > 0)
            {
                await Task.Delay(actualDelay, context.CancellationToken);
            }
        }
    }
}
