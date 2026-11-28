using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows;
using NumericalIntegration.Infrastructure;
using NumericalIntegration.Models;
namespace NumericalIntegration.ViewModels;
public sealed class MainViewModel : ObservableObject
{
    public ObservableCollection<IIntegrator> Strategies { get; } = new()
    {
        new RectangleIntegrator(), new TrapezoidIntegrator(), new SimpsonIntegrator()
    };
    public ObservableCollection<FunctionOption> Functions { get; } = new()
    {
        new("sin(x)", Math.Sin, x => -Math.Cos(x)),
        new("x", x => x, x => x * x / 2),
        new("x²", x => x * x, x => x * x * x / 3),
        new("cos(x)", Math.Cos, Math.Sin)
    };
    public ObservableCollection<IntegrationResult> Results { get; } = new();
    private FunctionOption? _selectedFunction;
    public FunctionOption? SelectedFunction { get => _selectedFunction; set => Set(ref _selectedFunction, value); }
    private IIntegrator? _selectedStrategy;
    public IIntegrator? SelectedStrategy { get => _selectedStrategy; set => Set(ref _selectedStrategy, value); }
    private string _a = "0";
    private string _b = "3.141592653589793";
    private string _n = "20";
    private string _status = "Задайте параметри і натисніть «Обчислити».";
    private string _selectedSummary = "";
    private PointCollection _rectangle = new();
    private PointCollection _trapezoid = new();
    private PointCollection _simpson = new();
    public string AText { get => _a; set => Set(ref _a, value); }
    public string BText { get => _b; set => Set(ref _b, value); }
    public string NText { get => _n; set => Set(ref _n, value); }
    public string Status { get => _status; set => Set(ref _status, value); }
    public string SelectedSummary { get => _selectedSummary; set => Set(ref _selectedSummary, value); }
    public PointCollection RectangleCurve { get => _rectangle; set => Set(ref _rectangle, value); }
    public PointCollection TrapezoidCurve { get => _trapezoid; set => Set(ref _trapezoid, value); }
    public PointCollection SimpsonCurve { get => _simpson; set => Set(ref _simpson, value); }
    public ICommand ComputeCommand { get; }
    public ICommand TestCommand { get; }
    public MainViewModel()
    {
        SelectedFunction = Functions[0];
        SelectedStrategy = Strategies[0];
        ComputeCommand = new RelayCommand(_ => Compute());
        TestCommand = new RelayCommand(_ => RunChecks());
        Compute();
    }
    private static bool TryNumber(string value, out double number) =>
        double.TryParse(value.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out number) && double.IsFinite(number);
    private void Compute()
    {
        if (!TryNumber(AText, out double a) || !TryNumber(BText, out double b) ||
            !int.TryParse(NText, out int n) || n < 2 || n > 100000 || n % 2 != 0 || SelectedFunction is null)
        {
            Status = "Помилка: a, b мають бути числами, n — парним від 2 до 100000.";
            return;
        }
        try
        {
            Results.Clear();
            double exact = SelectedFunction.Exact(a, b);
            foreach (var method in Strategies)
            {
                double value = method.Integrate(SelectedFunction.Function, a, b, n);
                double error = Math.Abs(value - exact);
                string relative = Math.Abs(exact) < 1e-12 ? "не визначена" : $"{error / Math.Abs(exact) * 100:F6} %";
                Results.Add(new(method.Name, value, error, relative));
            }
            var nValues = new[] { 10, 20, 40, 80, 160 };
            var datasets = Strategies.Select(method => nValues.Select(k =>
                Math.Abs(method.Integrate(SelectedFunction.Function, a, b, k) - exact)).ToArray()).ToArray();
            double max = Math.Max(datasets.SelectMany(errors => errors).Max(), 1e-15);
            var curves = new List<PointCollection>();
            foreach (var errors in datasets)
            {
                PointCollection points = new();
                for (int i = 0; i < errors.Length; i++) points.Add(new Point(25 + i * 110, 210 - errors[i] / max * 175));
                curves.Add(points);
            }
            RectangleCurve = curves[0];
            TrapezoidCurve = curves[1];
            SimpsonCurve = curves[2];
            var chosen = Results.FirstOrDefault(r => r.Method == SelectedStrategy?.Name);
            SelectedSummary = chosen is null ? "" : $"Обраний метод: {chosen.Method}; результат: {chosen.Value:F10}";
            Status = $"Еталон: {exact:F10}. Знак інтеграла враховує порядок меж.";
        }
        catch (Exception ex) when (ex is ArgumentException or ArithmeticException)
        {
            Status = ex.Message;
        }
    }
    private void RunChecks()
    {
        var s = new SimpsonIntegrator();
        bool a = Math.Abs(s.Integrate(x => x, 0, 1, 20) - 0.5) < 1e-12;
        bool b = Math.Abs(s.Integrate(Math.Sin, 0, Math.PI, 160) - 2) < 1e-7;
        bool c = Math.Abs(s.Integrate(x => x, 1, 0, 20) + 0.5) < 1e-12;
        Status = a && b && c ? "Самоперевірка: 3 з 3 пройдено." : "Самоперевірка: є відхилення.";
    }
}
