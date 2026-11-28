using System.Collections.ObjectModel;
using System.Windows.Input;
using DateNormalization.Infrastructure;
using DateNormalization.Models;
namespace DateNormalization.ViewModels;
public sealed class MainViewModel : ObservableObject
{
    private string _input = "Operation 5.May amount=1200 UAH\nDate: may-5; operator=ivan\nOperation Jul 16 amount=75.50 USD\nOperation 31-Feb amount=10\nDate 0-May\nNo date here";
    private string _status = "Використовується контрольний рік 2024 для календарної перевірки.";
    public string Input { get => _input; set => Set(ref _input, value); }
    public string Status { get => _status; set => Set(ref _status, value); }
    public ObservableCollection<ParsedLine> Rows { get; } = new();
    public ICommand NormalizeCommand { get; }
    public ICommand DemoCommand { get; }
    public MainViewModel()
    {
        NormalizeCommand = new RelayCommand(_ => Normalize());
        DemoCommand = new RelayCommand(_ => LoadDemo());
        Normalize();
    }
    private void LoadDemo()
    {
        Input = "5.May\nmay-5\nJul 16\n31-Feb\n0-May\nJulyfiyfuy16\nNo date";
        Normalize();
    }
    private void Normalize()
    {
        Rows.Clear();
        try
        {
            foreach (string line in Input.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None))
                if (!string.IsNullOrWhiteSpace(line)) Rows.Add(DateParser.Parse(line));
            Status = $"Рядків: {Rows.Count}; коректних: {Rows.Count(x => x.Status == "Коректна")}; відхилено: {Rows.Count(x => x.Status != "Коректна")}.";
        }
        catch (System.Text.RegularExpressions.RegexMatchTimeoutException)
        {
            Status = "Час розпізнавання перевищено. Скоротіть вхідний текст.";
        }
    }
}
