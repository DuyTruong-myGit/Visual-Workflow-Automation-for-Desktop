using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using FlowClick.Core.Interfaces;

namespace FlowClick.Core.Steps
{
    public class SetClipboardStep : WorkflowStep
    {
        private string _textTemplate = "{code}";

        public string TextTemplate
        {
            get => _textTemplate;
            set => SetField(ref _textTemplate, value);
        }

        public override async Task ExecuteAsync(IExecutionContext context)
        {
            if (!Enabled) return;

            string processedText = TextTemplate.Replace("{code}", context.CurrentCode);
            context.Logger.LogInformation("Executing SetClipboardStep: {Name} (Setting clipboard to: '{processedText}')", Name, processedText);

            await context.InputSimulator.SetClipboardTextAsync(processedText);
        }
    }
}
