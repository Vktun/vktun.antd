using System.ComponentModel;

namespace PackageConsumerPilot;

public sealed record DeviceOption(string Name, bool Disabled = false);

public sealed class DeviceSettings : INotifyPropertyChanged
{
    private DeviceOption? _device;
    public DeviceOption? Device
    {
        get => _device;
        set
        {
            if (Equals(_device, value)) return;
            _device = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Device)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
