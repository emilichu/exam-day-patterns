namespace ExamDay;

public static class Program
{
    public static void Main()
    {
        var university = University.Instance;
        university.Announce("The exam day has begun.");

        var attendees = new List<(IStudent Student, IArrivalStrategy Arrival)>
        {
            (
                new SuperConcentration(new Student("Ivan", StudentType.Prodigy)),
                new RunningJumpingArrival()
            ),
            (
                new FastWriting(new Telepathy(new Student("Maria", StudentType.FitnessManiac))),
                new TeleportationArrival()
            ),
            (
                new Student("Georgi", StudentType.Lucky),
                new SleepingBusArrival()
            )
        };

        foreach (var (student, arrival) in attendees)
        {
            Console.WriteLine();
            arrival.Arrive(student);
            var task = university.AssignTask(student);
            university.Announce($"Task assigned to {student.Describe()}: \"{task.Title}\".");
            student.Solve(task);
        }

        Console.WriteLine();
        university.Announce("The exam is over.");

        var sameUniversity = University.Instance;
        Console.WriteLine();
        Console.WriteLine($"Singleton check: same instance = {ReferenceEquals(university, sameUniversity)}");
    }
}
