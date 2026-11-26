using System;

namespace OSK.Petra.Engagements.Models;

public readonly struct EngagementProperty<T>(string name, T defaultValue = default!)
{
    #region Variables

    public string Name { get; } = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name can not be empty.") : name;

    public T DefaultValue { get; } = defaultValue;

    #endregion
}