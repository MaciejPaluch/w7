using System.Reflection;
using SharpArgs.Exceptions;


namespace SharpArgs;

/// <summary>
/// Provides functionality to validate all SharpOptions-derived classes within an assembly.
/// </summary>
public static class SharpOptionsAssemblyValidator
{
    /// <summary>
    /// Finds all concrete types inheriting from SharpOptions in the specified assembly and validates them.
    /// </summary>
    /// <param name="assembly">The assembly to scan for SharpOptions types.</param>
    /// <exception cref="AggregateException">Thrown if one or more validation errors occur, containing all caught exception instances.</exception>
    public static void ValidateAssembly(Assembly assembly)
    {
        var wyjatki = new List<Exception>();
        var typy = assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(SharpOptions)) && !t.IsAbstract);
        foreach (var typ in typy)
        {
            var instance = Activator.CreateInstance(typ) as SharpOptions;
            try
            {
                instance?.ValidateModel();
            }
            catch (SharpArgsException e)
            {
                wyjatki.Add(e);
            }
        }
        if (wyjatki.Count > 0)
        {
            throw new AggregateException(wyjatki);
        }
    }
}