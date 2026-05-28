namespace ExamDay;

public class SuperConcentration : SuperpowerDecorator
{
    public SuperConcentration(IStudent inner) : base(inner) { }

    protected override string PowerName => "Super-Concentration";
    protected override string PowerEffect => "ignores every distraction in the hall.";
}
