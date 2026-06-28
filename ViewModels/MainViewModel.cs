using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ChromeHistoryCleaner.Models;
using ChromeHistoryCleaner.Services;

namespace ChromeHistoryCleaner.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly ConfigService _configService = new();
    private readonly ChromeProfileService _profileService = new();
    private readonly HistoryCleanerService _cleanerService = new();

    private AppConfig _config;
    private string _username = string.Empty;
    private string _statusText = string.Empty;
    private bool _isCleaning;

    public ObservableCollection<string> ProfileNames { get; } = [];
    public ObservableCollection<string> Logs { get; } = [];

    public string Username
    {
        get => _username;
        set
        {
            if (_username == value) return;
            _username = value;
            OnPropertyChanged();
            _config.Username = value;
            _configService.Save(_config);
            RefreshProfiles();
        }
    }

    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; OnPropertyChanged(); }
    }

    public bool IsCleaning
    {
        get => _isCleaning;
        set
        {
            _isCleaning = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CanClean));
        }
    }

    public bool CanClean => !IsCleaning && ProfileNames.Count > 0;

    public ICommand CleanCommand { get; }
    public ICommand RefreshCommand { get; }

    public MainViewModel()
    {
        _config = _configService.Load();
        _username = _config.Username;

        CleanCommand = new Command(async () => await CleanAsync(), () => CanClean);
        RefreshCommand = new Command(RefreshProfiles);

        if (!string.IsNullOrWhiteSpace(_username))
            RefreshProfiles();
    }

    private void RefreshProfiles()
    {
        ProfileNames.Clear();

        if (string.IsNullOrWhiteSpace(_username))
        {
            StatusText = "Enter your Windows username above";
            OnPropertyChanged(nameof(CanClean));
            return;
        }

        var profiles = _profileService.GetProfiles(_username);
        foreach (var p in profiles)
            ProfileNames.Add(p.Name);

        StatusText = profiles.Count > 0
            ? $"{profiles.Count} profile(s) found"
            : "No Chrome profiles found at that path";

        OnPropertyChanged(nameof(CanClean));
    }

    private async Task CleanAsync()
    {
        if (_profileService.IsChromeRunning())
        {
            await Shell.Current.DisplayAlertAsync(
                "Chrome Is Running",
                "Please close Chrome before cleaning history.",
                "OK");
            return;
        }

        IsCleaning = true;
        Logs.Clear();
        StatusText = "Cleaning...";

        var profiles = _profileService.GetProfiles(_username);

        await Task.Run(() =>
        {
            foreach (var profile in profiles)
            {
                try
                {
                    var result = _cleanerService.Clean(profile.Path);
                    MainThread.BeginInvokeOnMainThread(() =>
                        Logs.Add($"✓  {profile.Name} — {result.VisitsDeleted} visits, {result.UrlsDeleted} URLs removed"));
                }
                catch (Exception ex)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                        Logs.Add($"✗  {profile.Name} — {ex.Message}"));
                }
            }
        });

        StatusText = "Done";
        IsCleaning = false;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
