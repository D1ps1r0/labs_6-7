using System.Collections.ObjectModel;
namespace DeanNotifications.Models;
public sealed class MarksChangedEventArgs : EventArgs
{
    public int StudentId { get; }
    public double? PreviousAverage { get; }
    public double? NewAverage { get; }
    public DateTime Timestamp { get; }
    public MarksChangedEventArgs(int id, double? oldAverage, double? newAverage)
    {
        StudentId = id;
        PreviousAverage = oldAverage;
        NewAverage = newAverage;
        Timestamp = DateTime.Now;
    }
}
public class Student
{
    private List<int> _marks = new();
    public int Id { get; }
    public string Name { get; }
    public IReadOnlyList<int> Marks => _marks;
    public double? Average => _marks.Count == 0 ? null : _marks.Average();
    public event EventHandler<MarksChangedEventArgs>? MarksChanged;
    public Student(int id, string name) { Id = id; Name = name; }
    public bool SetMarks(IEnumerable<int> values)
    {
        var list = values.ToList();
        if (list.Any(x => x < 1 || x > 5)) throw new ArgumentException("Оцінки мають бути від 1 до 5.");
        if (_marks.SequenceEqual(list)) return false;
        double? oldAverage = Average;
        _marks = list;
        OnMarksChanged(new(Id, oldAverage, Average));
        return true;
    }
    protected virtual void OnMarksChanged(MarksChangedEventArgs args) => MarksChanged?.Invoke(this, args);
}
public sealed record LogEntry(DateTime Timestamp, string Source, string Message);
public sealed class DeanOfficeNotifier
{
    public ObservableCollection<LogEntry> Notices { get; } = new();
    public int EventCount { get; private set; }
    private readonly HashSet<int> _warned = new();
    public void OnMarksChanged(object? sender, MarksChangedEventArgs args)
    {
        EventCount++;
        if (args.NewAverage is null || args.NewAverage >= 3)
        {
            _warned.Remove(args.StudentId);
            return;
        }
        if (args.PreviousAverage is null || !_warned.Add(args.StudentId)) return;
        Notices.Add(new(args.Timestamp, "Деканат", $"Студент №{args.StudentId}: середній бал {args.NewAverage:F2} нижче 3. Зверніть увагу."));
    }
}
public sealed class MarksLogger
{
    public ObservableCollection<LogEntry> Entries { get; } = new();
    public int EventCount { get; private set; }
    public void OnMarksChanged(object? sender, MarksChangedEventArgs args)
    {
        EventCount++;
        string before = args.PreviousAverage?.ToString("F2") ?? "немає";
        string after = args.NewAverage?.ToString("F2") ?? "немає";
        Entries.Add(new(args.Timestamp, "Журнал", $"Студент №{args.StudentId}: {before} → {after}"));
    }
}
