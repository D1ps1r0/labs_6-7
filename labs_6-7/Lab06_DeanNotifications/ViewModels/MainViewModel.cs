using System.Collections.ObjectModel;
using System.Windows.Input;
using DeanNotifications.Infrastructure;
using DeanNotifications.Models;
namespace DeanNotifications.ViewModels;
public sealed class MainViewModel : ObservableObject
{
    private readonly Student _student = new(101, "Марія Петренко");
    private readonly DeanOfficeNotifier _dean = new();
    private readonly MarksLogger _logger = new();
    private bool _deanSubscribed = true;
    private bool _loggerSubscribed = true;
    private string _marks = "5, 4, 5";
    private string _status = "Подія виникає лише після зміни списку оцінок.";
    private string _currentAverage = "немає оцінок";
    public string MarksText { get => _marks; set => Set(ref _marks, value); }
    public string Status { get => _status; set => Set(ref _status, value); }
    public string CurrentAverage { get => _currentAverage; set => Set(ref _currentAverage, value); }
    public bool DeanSubscribed { get => _deanSubscribed; private set { Set(ref _deanSubscribed, value); Notify(nameof(SubscriptionStatus)); } }
    public bool LoggerSubscribed { get => _loggerSubscribed; private set { Set(ref _loggerSubscribed, value); Notify(nameof(SubscriptionStatus)); } }
    public string SubscriptionStatus => $"Деканат: {(DeanSubscribed ? "підписано" : "відписано")}; журнал: {(LoggerSubscribed ? "підписано" : "відписано")}";
    public ObservableCollection<LogEntry> Notices => _dean.Notices;
    public ObservableCollection<LogEntry> Logs => _logger.Entries;
    public ICommand ApplyCommand { get; }
    public ICommand ToggleDeanCommand { get; }
    public ICommand ToggleLoggerCommand { get; }
    public ICommand DemoCommand { get; }
    public MainViewModel()
    {
        _student.MarksChanged += _dean.OnMarksChanged;
        _student.MarksChanged += _logger.OnMarksChanged;
        ApplyCommand = new RelayCommand(_ => Apply());
        ToggleDeanCommand = new RelayCommand(_ => ToggleDean());
        ToggleLoggerCommand = new RelayCommand(_ => ToggleLogger());
        DemoCommand = new RelayCommand(_ => Demo());
        _student.SetMarks(new[] { 5, 4, 5 });
        RefreshAverage();
    }
    private void Apply()
    {
        try
        {
            int[] marks = MarksText.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
            bool changed = _student.SetMarks(marks);
            RefreshAverage();
            Status = changed ? "Оцінки змінені; активні підписники повідомлені." : "Оцінки однакові: нової події немає.";
        }
        catch (Exception ex) when (ex is FormatException or OverflowException or ArgumentException)
        {
            Status = $"Некоректні оцінки: {ex.Message}";
        }
    }
    private void RefreshAverage() => CurrentAverage = _student.Average?.ToString("F2") ?? "немає оцінок";
    private void ToggleDean()
    {
        if (DeanSubscribed) _student.MarksChanged -= _dean.OnMarksChanged;
        else _student.MarksChanged += _dean.OnMarksChanged;
        DeanSubscribed = !DeanSubscribed;
        Status = SubscriptionStatus;
    }
    private void ToggleLogger()
    {
        if (LoggerSubscribed) _student.MarksChanged -= _logger.OnMarksChanged;
        else _student.MarksChanged += _logger.OnMarksChanged;
        LoggerSubscribed = !LoggerSubscribed;
        Status = SubscriptionStatus;
    }
    private void Demo()
    {
        MarksText = "5,4,5"; Apply();
        MarksText = "2,2,3"; Apply();
        MarksText = "2,2,3"; Apply();
        Status = "Демонстрація: зниження середнього балу і повтор однакових оцінок.";
    }
}
