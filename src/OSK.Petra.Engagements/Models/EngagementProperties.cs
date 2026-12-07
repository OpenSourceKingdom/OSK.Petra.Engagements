using System;
using System.Collections.Generic;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// A bag of custom values attached to scenarios and compositions, for analyzers and modifiers that need data the library doesn't model.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Values are keyed by <see cref="EngagementProperty{T}.Name"/>, ignoring case.</item>
/// </list>
/// </remarks>
public class EngagementProperties
{
    #region Variables

    private readonly Dictionary<string, object> _values;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates an empty property bag.
    /// </summary>
    public EngagementProperties()
    {
        _values = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
    }

    #endregion

    #region Api

    /// <summary>
    /// Gets the value stored for <paramref name="key"/>.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>If the stored value has a different type, it's converted with <see cref="Convert.ChangeType(object, Type)"/>, for example from <see cref="int"/> to <see cref="float"/>.</item>
    /// </list>
    /// </remarks>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="key">The property to get.</param>
    /// <returns>The stored value, or <see cref="EngagementProperty{T}.DefaultValue"/> if nothing is stored.</returns>
    /// <exception cref="InvalidCastException">The stored value can't be converted to <typeparamref name="T"/>.</exception>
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

    /// <summary>
    /// Stores <paramref name="value"/> for <paramref name="key"/>, replacing any existing value.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="key">The property to set.</param>
    /// <param name="value">The value to store.</param>
    /// <returns>This instance, for chaining.</returns>
    public EngagementProperties Set<T>(EngagementProperty<T> key, T value)
    {
        _values[key.Name] = value!;
        return this;
    }

    #endregion

}
