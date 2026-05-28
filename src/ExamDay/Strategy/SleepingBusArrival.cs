namespace ExamDay;

public class SleepingBusArrival : IArrivalStrategy
{
    public void Arrive(IStudent student)
    {
        Console.WriteLine($"  {student.Name} arrives after a long nap on the bus.");
    }
}
