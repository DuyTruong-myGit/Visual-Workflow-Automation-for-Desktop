using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using FlowClick.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace FlowClick.Core.Steps
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(ClickStep), typeDiscriminator: "click")]
    [JsonDerivedType(typeof(DelayStep), typeDiscriminator: "delay")]
    [JsonDerivedType(typeof(SetClipboardStep), typeDiscriminator: "set_clipboard")]
    [JsonDerivedType(typeof(KeyPressStep), typeDiscriminator: "key_press")]
    public abstract class WorkflowStep : System.ComponentModel.INotifyPropertyChanged
    {
        private string _name = string.Empty;
        private bool _enabled = true;
        private int _delayAfterMs = 100;

        public string Name
        {
            get => _name;
            set => SetField(ref _name, value);
        }

        public bool Enabled
        {
            get => _enabled;
            set => SetField(ref _enabled, value);
        }

        public int DelayAfterMs
        {
            get => _delayAfterMs;
            set => SetField(ref _delayAfterMs, value);
        }

        public abstract Task ExecuteAsync(IExecutionContext context);

        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }

        protected bool SetField<T>(ref T field, T value, [System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
