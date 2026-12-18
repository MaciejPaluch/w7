namespace MiniTest;

public class AssertionException: Exception
{
    public AssertionException(string message)
        : base(message)
    {
    }
}