namespace ExamDay;

public sealed class University
{
    private static readonly Lazy<University> _instance = new(() => new University());

    public static University Instance => _instance.Value;

    public string Name { get; }

    private University()
    {
        Name = "The One and Only University";
    }

    public IExamTask AssignTask(IStudent student) => ExamTaskFactory.Create(student.Type);

    public void Announce(string message)
    {
        Console.WriteLine($"[{Name}] {message}");
    }
}
