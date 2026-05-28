namespace ExamDay;

public class Student : IStudent
{
    public string Name { get; }
    public StudentType Type { get; }

    public Student(string name, StudentType type)
    {
        Name = name;
        Type = type;
    }

    public virtual string Describe() => $"{Name} ({Type})";

    public virtual void Solve(IExamTask task)
    {
        Console.WriteLine($"  {Name} solves \"{task.Title}\": {task.Description}");
    }
}
