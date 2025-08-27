using System;

namespace FluxDashboard.Services;

public class StateService
{
    public event Action? OnChange;

    private string? _currentNamespace;
    public string CurrentNamespace
    { 
        get => _currentNamespace ?? "default";
        set
        {
            _currentNamespace = value;
            NotifyStateChanged();
        }
    }
    public List<string> Namespaces { get; set; } = new() { "default" };

    private void NotifyStateChanged() => OnChange?.Invoke();
}
