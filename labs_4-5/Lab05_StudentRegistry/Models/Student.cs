using StudentRegistry.Infrastructure;
namespace StudentRegistry.Models;
public sealed class Student : ObservableObject
{
    private int _id;
    private string _name = "";
    private int _age;
    private double _mass;
    private List<int> _marks = new();
    public int Id { get => _id; set => Set(ref _id, value); }
    public string Name { get => _name; set => Set(ref _name, value); }
    public int Age { get => _age; set => Set(ref _age, value); }
    public double Mass { get => _mass; set => Set(ref _mass, value); }
    public List<int> Marks
    {
        get => _marks;
        set { _marks = value ?? new(); Notify(); Notify(nameof(AverageMark)); Notify(nameof(MarksText)); }
    }
    public double AverageMark => Marks.Count == 0 ? 0 : Marks.Average();
    public string MarksText => string.Join(", ", Marks);
}
public sealed class StudentGroup
{
    public string Name { get; set; } = "КН-21";
    public List<Student> Students { get; set; } = new();
}
