using static System.Console;
using System.Reflection;
namespace SharpArgs.Console;

public sealed class Program
{
    static void Main(string[] args)
    {
        try
        {
            Assembly? assembly = Assembly.GetEntryAssembly();
            if (assembly is null) return;
            SharpOptionsAssemblyValidator.ValidateAssembly(assembly);
            WriteLine("All SharpOptions models are valid.");
        }
        catch (AggregateException ex)
        {
            WriteLine("SharpOptions model validation failed with the following errors:");

            var oldColor = ForegroundColor;
            ForegroundColor = ConsoleColor.Red;
            foreach (var innerEx in ex.InnerExceptions)
            {
                WriteLine($"  - [{innerEx.GetType().Name}] {innerEx.Message}");
            }
            ForegroundColor = oldColor;
        }

        WriteLine("Press any key to continue...");
        ReadKey();
    }
}