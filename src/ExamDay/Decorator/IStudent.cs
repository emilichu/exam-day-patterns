namespace ExamDay;

public interface IStudent
{
    string Name { get; }
    StudentType Type { get; }
    string Describe();
    void Solve(IExamTask task);
}
