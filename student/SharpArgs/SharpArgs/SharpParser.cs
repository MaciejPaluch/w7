using System.Reflection;
using SharpArgs.Attributes;
namespace SharpArgs;

/// <summary>
/// A parser for command-line arguments that populates an options model.
/// </summary>
/// <typeparam name="T">The type of the options model, which must inherit from <see cref="SharpOptions"/>.</typeparam>
public class SharpParser<T>
    where T : SharpOptions, new()
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SharpParser{T}"/> class.
    /// </summary>
    public SharpParser()
    {
    }

    /// <summary>
    /// Parses the command-line arguments and populates a new instance of the options model.
    /// </summary>
    /// <param name="args">The command-line arguments to parse.</param>
    /// <returns>A <see cref="ParseResult{T}"/> containing the populated options object and any errors.</returns>
    public ParseResult<T> Parse(string[] args)
    {
        List<string> errors = [];
        var instancja = Activator.CreateInstance<T>();
        Dictionary<char, PropertyInfo> krotkie = new Dictionary<char, PropertyInfo>();
        Dictionary<string, PropertyInfo> dlugie = new Dictionary<string, PropertyInfo>();
        var wlasciwosci = typeof(T).GetProperties();
        foreach (var wlasciwosc in wlasciwosci)
        {
            var flag = wlasciwosc.GetCustomAttribute<FlagAttribute>();
            var option = wlasciwosc.GetCustomAttribute<OptionAttribute>();
            if (flag is not null)
            {
                krotkie.Add(flag.Short,wlasciwosc);
                if (flag.Long is not null)
                {
                    dlugie.Add(flag.Long,wlasciwosc); 
                }
                
            }
            if (option is not null)
            {
                krotkie.Add(option.Short,wlasciwosc);
                if (option.Long is not null)
                {
                    dlugie.Add(option.Long,wlasciwosc); 
                }
            }
        }
        for (int i = 0;i < args.Length;i++)
        {
            
            if (args[i].StartsWith("--"))
            {
                var dluga = args[i][2..];
                if (dlugie.TryGetValue(dluga, out var property))
                {
                    property.SetValue(instancja, true);
                }
                else
                {
                    errors.Add($"Unknown option: {args[i]}.");
                }
                
            }else if (args[i].StartsWith("-"))
            {
                if (args[i].Length == 2 )
                {
                    char krotka = args[i][1];
                    if (krotkie.TryGetValue(krotka, out var property))
                    {
                        property.SetValue(instancja, true);
                    }
                    else
                    {
                        errors.Add($"Unknown option: {args[i]}.");
                    }
                }
                else
                {
                    errors.Add($"Unknown option: {args[i]}.");
                }
            }
            else
            {
                errors.Add($"Unknown option: {args[i]}.");
            }
        }

        ParseResult<T> answer;
        if (errors.Count > 0)
        {
            answer = new ParseResult<T>(errors);
        }
        else
        {
            answer = new ParseResult<T>(instancja);
        }

        return answer;
    }
}