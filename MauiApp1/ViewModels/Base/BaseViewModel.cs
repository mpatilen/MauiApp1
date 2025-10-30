using CommunityToolkit.Mvvm.ComponentModel;

namespace MauiApp1.ViewModels.Base;

/// <summary>
/// Base ViewModel class for all ViewModels in the application.
/// Uses CommunityToolkit.Mvvm for simplified MVVM implementation.
/// 
/// React Equivalent: This is like a custom hook with state management built-in.
/// The [ObservableObject] attribute provides INotifyPropertyChanged automatically.
/// </summary>
public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    private bool _isBusy;

    [ObservableProperty]
    private string _title = string.Empty;

    /// <summary>
    /// Inverse of IsBusy - useful for enabling/disabling UI elements
    /// </summary>
    public bool IsNotBusy => !IsBusy;

    /// <summary>
    /// Set loading state with optional message
    /// </summary>
    /// <param name="isBusy">Loading state</param>
    /// <param name="busyMessage">Optional loading message</param>
    public virtual void SetBusyState(bool isBusy, string busyMessage = "")
    {
        IsBusy = isBusy;
        if (!string.IsNullOrEmpty(busyMessage))
        {
            Title = busyMessage;
        }
    }
}

