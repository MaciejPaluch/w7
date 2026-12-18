using System.Reflection;
using SharpArgs.Attributes;
using SharpArgs.Exceptions;

namespace SharpArgs;

/// <summary>
/// An abstract base class for defining command-line option models.
/// Provides validation logic for flag and options.
/// </summary>
public abstract class SharpOptions
{
    private readonly List<PropertyInfo> _properties = [];

    public SharpOptions()
    {
        _properties = this.GetType().GetProperties().ToList();
    }

    /// <summary>
    /// Validates all properties marked with the <see cref="FlagAttribute"/>.
    /// </summary>
    /// <exception cref="InvalidTypeException">Thrown if a flag property is not of type <see cref="bool"/>.</exception>
    /// <exception cref="DuplicateValuesException{T}">Thrown if duplicate short names are found among flags.</exception>
    public virtual void ValidateFlags()
    {
        List<char> krotkie = new List<char>();
        foreach (var property in _properties)
        {
            var attribute = property.GetCustomAttribute<FlagAttribute>();
            if (attribute is not null)
            {
                if (property.PropertyType != typeof(bool))
                {
                    throw new InvalidTypeException(property.PropertyType);
                }

                char skrot = attribute.Short;
                krotkie.Add(skrot);
            }
        }

        var duplikaty = krotkie.FindDuplicates().ToList();
        if (duplikaty.Count > 0)
        {
            throw new DuplicateValuesException<char>(duplikaty);
        }
    }

    /// <summary>
    /// Validates all properties marked with the <see cref="OptionAttribute"/>
    /// </summary>
    /// <exception cref="InvalidTypeException">Thrown if an option property's type is not a <see cref="string"/> and does not implement <see cref="IParsable{TSelf}"/>.</exception>
    public virtual void ValidateOptions()
    {
        foreach (var property in _properties)
        {
            if (property.IsDefined(typeof(OptionAttribute)))
            {
                var attribute = property.PropertyType.GetInterfaces().Any(i=>i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IParsable<>));
                if (!attribute && property.PropertyType!=typeof(string))
                {
                    throw new InvalidTypeException(property.PropertyType);
                }
            }
        }
    }

    /// <summary>
    /// Validates the entire options model by calling all individual validation methods.
    /// </summary>
    public void ValidateModel()
    {
        ValidateFlags();
        ValidateOptions();
    }
}