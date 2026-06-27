using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using FlowClick.Core.Interfaces;

namespace FlowClick.Core.Steps
{
    public enum MouseClickType
    {
        LeftClick,
        DoubleLeftClick,
        RightClick
    }

    public class ClickStep : WorkflowStep
    {
        private int _x;
        private int _y;
        private MouseClickType _clickType = MouseClickType.LeftClick;

        public int X
        {
            get => _x;
            set => SetField(ref _x, value);
        }

        public int Y
        {
            get => _y;
            set => SetField(ref _y, value);
        }

        public MouseClickType ClickType
        {
            get => _clickType;
            set => SetField(ref _clickType, value);
        }

        // Static list for XAML ItemsSource binding
        public static IReadOnlyList<MouseClickType> ClickTypes { get; } = new[]
        {
            MouseClickType.LeftClick,
            MouseClickType.DoubleLeftClick,
            MouseClickType.RightClick
        };

        public override async Task ExecuteAsync(IExecutionContext context)
        {
            if (!Enabled) return;

            context.Logger.LogInformation("Executing ClickStep: {Name} ({ClickType} at {X}, {Y})", Name, ClickType, X, Y);

            switch (ClickType)
            {
                case MouseClickType.LeftClick:
                    await context.InputSimulator.ClickLeftAsync(X, Y);
                    break;
                case MouseClickType.DoubleLeftClick:
                    await context.InputSimulator.DoubleClickLeftAsync(X, Y);
                    break;
                case MouseClickType.RightClick:
                    await context.InputSimulator.ClickRightAsync(X, Y);
                    break;
            }
        }
    }
}
