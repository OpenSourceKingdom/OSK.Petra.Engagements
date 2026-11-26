using System;
using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

public class EngagementProperties
{
    #region Variables

    private readonly Dictionary<string, object> _values;

    #endregion

    #region Constructors

    public EngagementProperties()
    {
        _values = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
    }

    #endregion

    #region Api

    public T Get<T>(EngagementProperty<T> key)
    {
        if (!_values.TryGetValue(key.Name, out var propertyValue))
        {
            return key.DefaultValue;
        }
        if (propertyValue is T typed)
        {
            return typed;
        }

        return (T)Convert.ChangeType(propertyValue, typeof(T)); // int -> float etc.
    }

    public EngagementProperties Set<T>(EngagementProperty<T> key, T value)
    {
        _values[key.Name] = value!;
        return this;
    }

    #endregion

}
