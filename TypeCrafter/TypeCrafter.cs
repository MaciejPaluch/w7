using System.Reflection;
using System.Globalization;
namespace TypeCrafter;

public class ParseException : Exception
{
    public ParseException() { }

    public ParseException(string message) 
        : base(message) { }

    public ParseException(string message, Exception innerException) 
        : base(message, innerException) { }
}

public static class TypeCrafter
{
    public static T CraftInstance<T>()
    {
        ConstructorInfo? constructor = typeof(T).GetConstructor(Type.EmptyTypes);
        if (constructor is null)
        {
            throw new InvalidOperationException("Brak konstruktora bezparametrowego!");
        }
        T? obiekt = (T)constructor.Invoke([]);
        Console.WriteLine($"Constructing instance of type {typeof(T)}...");
        foreach (var property in typeof(T).GetProperties())
        {
            if (property.PropertyType == typeof(string))
            {
                Console.WriteLine($"Provide a value of type {property.PropertyType} for {property.Name}:");
                string? linia = Console.ReadLine();
                if (linia is not null)
                {
                    property.SetValue(obiekt,linia);
                }
            }

            else if (property.PropertyType.GetInterfaces().Any(item=>item.IsGenericType&& item.GetGenericTypeDefinition()==typeof(IParsable<>))
                || property.PropertyType.GetMethods(BindingFlags.Static | BindingFlags.Public).Any(item=>item.Name == "TryParse"))
            {
                Console.WriteLine($"Provide a value of type {property.PropertyType} for {property.Name}:");
                string? linia = Console.ReadLine();
                if (linia is not null)
                {
                    MethodInfo? method = property.PropertyType.GetMethod("TryParse",BindingFlags.Static | BindingFlags.Public,
                        [typeof(string),typeof(IFormatProvider),property.PropertyType.MakeByRefType()]);
                    object?[] tablica = [linia,CultureInfo.CurrentCulture, null];
                    if ((bool)method.Invoke(null, tablica))
                    {
                        property.SetValue(obiekt,tablica[2]);
                    }
                    else
                    {
                        throw new ParseException();
                    }
                }
            }
            else
            {
                var szablon = typeof(TypeCrafter).GetMethod("CraftInstance");
                var metoda = szablon?.MakeGenericMethod(property.PropertyType);
                object?[] tablica = [];
                var wlasciwosc = metoda?.Invoke(null,tablica);
                property.SetValue(obiekt,wlasciwosc);
            }   
        }
        return obiekt;
    }
}