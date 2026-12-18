// ConfigBinder.cs (do uzupełnienia – Etapy 1, 2, 3, Bonus)
using System.Globalization;
using System.Reflection;

namespace MiniConfig.Lib;

public sealed record SectionRegistration(Type ImplementationType, bool Cached);

public class ConfigBinder
{
    private readonly Dictionary<Type, SectionRegistration> _registrations = new();
    private readonly Dictionary<Type, object> _cache = new();
    private readonly Dictionary<string, string> _settings = new();

    public IReadOnlyCollection<Type> Sections => _registrations.Keys;

    public void SetSetting(string key, string value) => _settings[key] = value;

    public void Register(Type sectionType, Type implementationType, bool cached = false)
        => _registrations[sectionType] = new SectionRegistration(implementationType, cached);

    public SectionRegistration? GetRegistration(Type sectionType)
        => _registrations.GetValueOrDefault(sectionType);

    public T Build<T>() => (T)Build(typeof(T));

    public void RegisterAll(Assembly assembly)
    {
        var types = assembly.GetTypes().Where(t => t.IsDefined(typeof(ConfigSectionAttribute)));
        foreach (var type in types)
        {
            var attribute = type.GetCustomAttribute<ConfigSectionAttribute>();
            if (!attribute.SectionType.IsAssignableFrom(type))
            {
                throw new InvalidOperationException($"Type {type.Name} is not assignable to {attribute.SectionType.Name}.");
            }
            Register(attribute.SectionType, type, attribute.Cached);
        }
    }

    public object Build(Type sectionType)
    {
        if (!_registrations.TryGetValue(sectionType, out var sectionRegistration))
        {
            throw new InvalidOperationException($"Section {sectionType.Name} is not registered.");
        }

        if (sectionRegistration.Cached && _cache.TryGetValue(sectionType, out var cached))
        {
            return cached;
        }

        var implType = sectionRegistration.ImplementationType;
        var constructor = implType.GetConstructors().Single();
        List<object> args = [];

        foreach (var parameter in constructor.GetParameters())
        {
            if (parameter.ParameterType.IsPrimitive || parameter.ParameterType == typeof(string))
            {
                var key = $"{implType.Name}.{parameter.Name}";
                if (!_settings.TryGetValue(key, out var wartosc))
                {
                    throw new InvalidOperationException($"Missing setting: {key}.");
                }

                var konwersja = Convert.ChangeType(wartosc, parameter.ParameterType, CultureInfo.InvariantCulture);
                args.Add(konwersja);
            }
            else
            {
                args.Add(Build(parameter.ParameterType));
            }
        }

        var answer = constructor.Invoke(args.ToArray());

        foreach (var wlasciwosc in implType.GetProperties())
        {
            if (!wlasciwosc.CanWrite)
                continue;

            var attribute = wlasciwosc.GetCustomAttribute<SettingAttribute>();
            if (attribute is null)
                continue;

            if (!_settings.TryGetValue(attribute.Key, out var wartosc))
            {
                throw new InvalidOperationException($"Missing setting: {attribute.Key}.");
            }

            var konwersja = Convert.ChangeType(wartosc, wlasciwosc.PropertyType, CultureInfo.InvariantCulture);
            wlasciwosc.SetValue(answer, konwersja);
        }

        if (sectionRegistration.Cached)
        {
            _cache[sectionType] = answer;
        }

        return answer;
    }
}