using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows.Data;
using System.Windows.Input;
using StudentRegistry.Infrastructure;
using StudentRegistry.Models;
namespace StudentRegistry.ViewModels;
public sealed class MainViewModel : ObservableObject
{
    private readonly Repository<Student> _repository = new();
    private static readonly string DataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CSharpLabs", "Lab05", "students.json");
    private readonly Dictionary<string, Comparison<Student>> _sorters = new(StringComparer.OrdinalIgnoreCase)
    {
        ["name"] = (a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase),
        ["age"] = (a, b) => a.Age.CompareTo(b.Age),
        ["mass"] = (a, b) => a.Mass.CompareTo(b.Mass),
        ["mark"] = (a, b) => a.AverageMark.CompareTo(b.AverageMark)
    };
    public ObservableCollection<Student> Students { get; } = new();
    public ICollectionView StudentsView { get; }
    public string[] SortOptions { get; } = { "name", "age", "mass", "mark" };
    private Student? _selected;
    private string _id = "";
    private string _name = "";
    private string _age = "18";
    private string _mass = "70";
    private string _marks = "5, 4, 5";
    private string _search = "";
    private string _minimum = "0";
    private string _sort = "name";
    private string _status = "";
    public Student? Selected
    {
        get => _selected;
        set
        {
            if (!Set(ref _selected, value) || value is null) return;
            IdText = value.Id.ToString(); NameText = value.Name;
            AgeText = value.Age.ToString(); MassText = value.Mass.ToString(CultureInfo.InvariantCulture);
            MarksText = string.Join(", ", value.Marks);
        }
    }
    public string IdText { get => _id; set => Set(ref _id, value); }
    public string NameText { get => _name; set => Set(ref _name, value); }
    public string AgeText { get => _age; set => Set(ref _age, value); }
    public string MassText { get => _mass; set => Set(ref _mass, value); }
    public string MarksText { get => _marks; set => Set(ref _marks, value); }
    public string SearchText { get => _search; set { if (Set(ref _search, value)) StudentsView.Refresh(); } }
    public string MinimumText { get => _minimum; set { if (Set(ref _minimum, value)) StudentsView.Refresh(); } }
    public string SelectedSort { get => _sort; set { if (Set(ref _sort, value)) ApplySort(); } }
    public string Status { get => _status; set => Set(ref _status, value); }
    public ICommand AddCommand { get; }
    public ICommand UpdateCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand LoadCommand { get; }
    public ICommand SampleCommand { get; }
    public MainViewModel()
    {
        StudentsView = CollectionViewSource.GetDefaultView(Students);
        StudentsView.Filter = Filter;
        ApplySort();
        AddCommand = new RelayCommand(_ => Add());
        UpdateCommand = new RelayCommand(_ => Update(), _ => Selected is not null);
        DeleteCommand = new RelayCommand(_ => Delete(), _ => Selected is not null);
        SaveCommand = new RelayCommand(_ => Save());
        LoadCommand = new RelayCommand(_ => Load());
        SampleCommand = new RelayCommand(_ => Seed());
        Seed();
    }
    private bool Filter(object obj)
    {
        if (obj is not Student student) return false;
        if (!double.TryParse(MinimumText.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double min)) return false;
        return student.Name.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase) && student.AverageMark >= min;
    }
    private void ApplySort()
    {
        if (StudentsView is ListCollectionView view && _sorters.TryGetValue(SelectedSort, out var comparison))
            view.CustomSort = Comparer<Student>.Create(comparison);
        StudentsView.Refresh();
    }
    private Student ParseStudent()
    {
        if (!int.TryParse(IdText, out int id) || id < 1) throw new ArgumentException("ID має бути додатним цілим числом.");
        if (string.IsNullOrWhiteSpace(NameText)) throw new ArgumentException("Укажіть ім’я.");
        if (!int.TryParse(AgeText, out int age) || age < 14 || age > 100) throw new ArgumentException("Вік: від 14 до 100 років.");
        if (!double.TryParse(MassText.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double mass) || !double.IsFinite(mass) || mass <= 0) throw new ArgumentException("Маса має бути додатною.");
        string[] parts = MarksText.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
        List<int> marks = new();
        foreach (string part in parts)
        {
            if (!int.TryParse(part, out int mark) || mark < 1 || mark > 5) throw new ArgumentException("Оцінки мають бути від 1 до 5.");
            marks.Add(mark);
        }
        return new() { Id = id, Name = NameText.Trim(), Age = age, Mass = mass, Marks = marks };
    }
    private void Add()
    {
        try
        {
            Student student = ParseStudent();
            if (_repository.Find(s => s.Id == student.Id) is not null) throw new ArgumentException("Такий ID уже існує.");
            _repository.Add(student);
            Students.Add(student);
            StudentsView.Refresh();
            Status = $"Додано: {student.Name}.";
        }
        catch (ArgumentException ex) { Status = ex.Message; }
    }
    private void Update()
    {
        if (Selected is null) return;
        try
        {
            Student replacement = ParseStudent();
            if (_repository.Find(s => s.Id == replacement.Id && s != Selected) is not null) throw new ArgumentException("ID зайнятий.");
            int index = Students.IndexOf(Selected);
            _repository.Update(Selected, replacement);
            Students[index] = replacement;
            Selected = replacement;
            StudentsView.Refresh();
            Status = "Запис оновлено.";
        }
        catch (ArgumentException ex) { Status = ex.Message; }
    }
    private void Delete()
    {
        if (Selected is null) return;
        _repository.Remove(Selected);
        Students.Remove(Selected);
        Selected = null;
        Status = "Запис видалено.";
    }
    private void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DataPath)!);
            var group = new StudentGroup { Students = _repository.GetAll().ToList() };
            File.WriteAllText(DataPath, JsonSerializer.Serialize(group, new JsonSerializerOptions { WriteIndented = true }));
            Status = $"JSON збережено: {DataPath}";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Status = $"Помилка збереження: {ex.Message}"; }
    }
    private void Load()
    {
        try
        {
            if (!File.Exists(DataPath)) { Status = "Файл ще не створено. Спочатку збережіть дані."; return; }
            var group = JsonSerializer.Deserialize<StudentGroup>(File.ReadAllText(DataPath)) ?? throw new JsonException("Порожній документ.");
            if (group.Students is null) throw new JsonException("Відсутній список студентів.");
            if (group.Students.GroupBy(s => s.Id).Any(g => g.Count() > 1)) throw new JsonException("Повторювані ID.");
            _repository.Clear(); Students.Clear();
            foreach (Student student in group.Students) { _repository.Add(student); Students.Add(student); }
            StudentsView.Refresh(); Status = $"Завантажено {Students.Count} записів.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { Status = $"Помилка читання JSON: {ex.Message}"; }
    }
    private void Seed()
    {
        _repository.Clear(); Students.Clear();
        var demo = new[]
        {
            new Student { Id = 1, Name = "Олена Коваль", Age = 18, Mass = 62, Marks = new() { 5, 4, 5 } },
            new Student { Id = 2, Name = "Іван Мельник", Age = 19, Mass = 74, Marks = new() { 3, 4, 3 } },
            new Student { Id = 3, Name = "Марія Бондар", Age = 18, Mass = 57, Marks = new() { 5, 5, 5 } },
            new Student { Id = 4, Name = "Артем Шевчук", Age = 20, Mass = 81, Marks = new() { 2, 3, 4 } }
        };
        foreach (var student in demo) { _repository.Add(student); Students.Add(student); }
        StudentsView.Refresh(); Status = "Демонстраційний реєстр завантажено.";
    }
}
