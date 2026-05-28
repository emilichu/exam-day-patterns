namespace ExamDay;

public class FastWriting : SuperpowerDecorator
{
    public FastWriting(IStudent inner) : base(inner) { }

    protected override string PowerName => "Fast-Writing";
    protected override string PowerEffect => "fills three pages every minute.";
}
