namespace ExamDay;

public class RunningJumpingArrival : IArrivalStrategy
{
    public void Arrive(IStudent student)
    {
        Console.WriteLine($"  {student.Name} arrives running and jumping over puddles.");
    }
}
