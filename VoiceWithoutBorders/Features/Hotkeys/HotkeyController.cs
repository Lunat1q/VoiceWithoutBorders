using System.ComponentModel;
using System.Windows;
using VoiceWithoutBorders.Features.Main;
using VoiceWithoutBorders.Infrastructure.Interop;
using VoiceWithoutBorders.Localization;

namespace VoiceWithoutBorders.Features.Hotkeys;

/// <summary>
/// Keeps the system-wide shortcuts in sync with the user's bindings and reports, in plain words, any that
/// could not be registered.
/// </summary>
public sealed class HotkeyController(IGlobalHotkeys hotkeys, MainViewModel vm) : IDisposable
{
    private static readonly HashSet<string> BindingProperties =
        [
            nameof(MainViewModel.ToggleMicHotkey), nameof(MainViewModel.ToggleSoundHotkey), nameof(MainViewModel.StartStopHotkey),
            nameof(MainViewModel.PushToTalkHotkey),
        ];

    private bool _paused;

    public void Start(Window window)
    {
        hotkeys.Attach(window);
        vm.PropertyChanged += OnPropertyChanged;
        HotkeyBox.CapturingChanged += OnCapturingChanged;
        RegisterAll();
    }

    public void RegisterAll()
    {
        hotkeys.UnregisterAll();
        if (_paused)
            return;

        var problems = new List<string>();
        var taken = new Dictionary<HotkeyBinding, string>();
        Register(vm.ToggleMicHotkey, Strings.Hotkeys_NameMic, () => vm.MicEnabled = !vm.MicEnabled);
        Register(vm.ToggleSoundHotkey, Strings.Hotkeys_NameSound, () => vm.SoundEnabled = !vm.SoundEnabled);
        Register(vm.StartStopHotkey, Strings.Hotkeys_NameStartStop, () => vm.ToggleStreamingCommand.Execute(null));
        Register(vm.PushToTalkHotkey, Strings.Hotkeys_NamePushToTalk, null);
        vm.HotkeyStatus = problems.Count == 0 ? Strings.Hotkeys_AllWork : string.Join(Environment.NewLine, problems);

        // A null action means push to talk: held, not pressed.
        void Register(HotkeyBinding? binding, string name, Action? action)
        {
            if (binding is null)
                return;
            if (taken.TryGetValue(binding, out var other))
                problems.Add(string.Format(Strings.Hotkeys_Duplicate, binding, other, name));
            else if (!(action is null
                         ? hotkeys.RegisterHold(binding.Modifiers, binding.Key, () => vm.IsTalking = true, () => vm.IsTalking = false)
                         : hotkeys.Register(binding.Modifiers, binding.Key, action)))
                problems.Add(string.Format(Strings.Hotkeys_Taken, binding, name));
            else
                taken[binding] = name;
        }
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is { } name && BindingProperties.Contains(name))
            RegisterAll();
    }

    private void OnCapturingChanged(bool capturing)
    {
        _paused = capturing;
        RegisterAll();
    }

    public void Dispose()
    {
        vm.PropertyChanged -= OnPropertyChanged;
        HotkeyBox.CapturingChanged -= OnCapturingChanged;
        hotkeys.Dispose();
    }
}
