namespace ExamDay;

public class TeleportationArrival : IArrivalStrategy
{
    public void Arrive(IStudent student)
    {
        Console.WriteLine($"  {student.Name} teleports straight into the exam hall.");
    }
}
