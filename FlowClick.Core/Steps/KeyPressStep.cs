using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using FlowClick.Core.Interfaces;

namespace FlowClick.Core.Steps
{
    public class KeyPressStep : WorkflowStep
    {
        private string _keyCombination = "enter";

        public string KeyCombination
        {
            get => _keyCombination;
            set => SetField(ref _keyCombination, value);
        }

        public override async Task ExecuteAsync(IExecutionContext context)
        {
            if (!Enabled) return;

            context.Logger.LogInformation("Executing KeyPressStep: {Name} (Sending key combination: '{KeyCombination}')", Name, KeyCombination);
            await context.InputSimulator.SendKeyPressAsync(KeyCombination);
        }
    }
}
