namespace MiniTest;

public static class Assert
{
    public static void ThrowsException<TException>(Action action, string message = "")
    {
        bool found = false;
        try
        {
            action();
        }
        catch (Exception e)
        {
            if (e is not TException)
            {
                throw new AssertionException(
                    $"Oczekiwano wyjątku typu <{typeof(TException)}> ale otrzymano <{e.GetType()}>. {message}");
            }

            found = true;
        }
        if (!found)
        {
            throw new AssertionException(
                $"Oczekiwano wyjątku typu <{typeof(TException)}> ale żaden wyjątek nie został wyrzucony. {message}");
        }
        
    }

    public static void AreEqual<T>(T? expected, T? actual, string message = "")
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new AssertionException($"Oczekiwano: {expected}. Otrzymano: {actual}. {message}");
        }
    }
    
    public static void AreNotEqual<T>(T? notExpected, T? actual, string message = "")
    {
        if (EqualityComparer<T>.Default.Equals(notExpected, actual))
        {
            throw new AssertionException($"Oczekiwano dowolnej wartości poza: {notExpected}. Otrzymano: {actual}. {message}");
        }
    }
    
    public static void IsTrue(bool condition, string message = "")
    {
        if (!condition)
        {
            throw new AssertionException($"Oczekiwano że warunek logiczny bedzie prawdziwy. {message}");
        }
    }
    
    public static void IsFalse(bool condition, string message = "")
    {
        if (condition)
        {
            throw new AssertionException($"Oczekiwano że warunek logiczny bedzie falszywy. {message}");
        }
    }

    public static void Fail(string message = "")
    {
        throw new AssertionException($"Test nieudany. {message}");
    }
}