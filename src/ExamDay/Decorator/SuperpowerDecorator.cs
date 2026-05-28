namespace ExamDay;

public abstract class SuperpowerDecorator : IStudent
{
    protected readonly IStudent Inner;

    protected SuperpowerDecorator(IStudent inner)
    {
        Inner = inner;
    }

    public string Name => Inner.Name;
    public StudentType Type => Inner.Type;

    protected abstract string PowerName { get; }
    protected abstract string PowerEffect { get; }

    public virtual string Describe() => $"{Inner.Describe()} + {PowerName}";

    public virtual void Solve(IExamTask task)
    {
        Inner.Solve(task);
        Console.WriteLine($"    ...empowered by {PowerName}: {PowerEffect}");
    }
}
