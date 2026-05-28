namespace ExamDay;

public class Telepathy : SuperpowerDecorator
{
    public Telepathy(IStudent inner) : base(inner) { }

    protected override string PowerName => "Telepathy";
    protected override string PowerEffect => "reads the professor's thoughts.";
}
