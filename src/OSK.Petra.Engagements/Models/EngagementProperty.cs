using System;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// A typed key for a value in <see cref="EngagementProperties"/>.
/// </summary>
/// <typeparam name="T">The type of the value.</typeparam>
/// <param name="name">The property name. Names are compared ignoring case.</param>
/// <param name="defaultValue">The value returned when nothing is stored for this property.</param>
/// <exception cref="ArgumentException"><paramref name="name"/> is <see langword="null"/>, empty, or whitespace.</exception>
public readonly struct EngagementProperty<T>(string name, T defaultValue = default!)
{
    #region Variables

    /// <summary>
    /// The property name. Names are compared ignoring case.
    /// </summary>
    public string Name { get; } = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name can not be empty.") : name;

    /// <summary>
    /// The value returned when nothing is stored for this property.
    /// </summary>
    public T DefaultValue { get; } = defaultValue;

    #endregion
}
