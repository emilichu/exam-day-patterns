namespace ExamDay;

public static class ExamTaskFactory
{
    public static IExamTask Create(StudentType type) => type switch
    {
        StudentType.Prodigy => new FunTask(),
        StudentType.FitnessManiac => new IncomprehensibleTask(),
        StudentType.Lucky => new EasyTask(),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}
