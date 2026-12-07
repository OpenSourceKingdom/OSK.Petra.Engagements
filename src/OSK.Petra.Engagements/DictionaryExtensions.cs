using OSK.Petra.Engagements.Models;
using System;
using System.Collections.Generic;

namespace OSK.Petra.Engagements;

/// <summary>
/// Helpers for the applied-modifier lookups that analyzers build while processing a matchup.
/// </summary>
public static class DictionaryExtensions
{
    extension(Dictionary<EngagementComposition, List<AppliedEngagementModifier>> lookup)
    {
        /// <summary>
        /// Merges the applied modifiers from <paramref name="other"/> into this lookup.
        /// </summary>
        /// <remarks>
        /// 💡Notes:
        /// <list type="bullet">
        /// <item>Entries are copied, not shared.</item>
        /// <item>
        /// When this lookup already has an entry for the same modifier and holder (compared by reference), the entry is replaced
        /// with the copy, so its usage counts reflect the latest roll. Otherwise the copy is appended.
        /// </item>
        /// </list>
        /// </remarks>
        /// <param name="other">The lookup to merge in.</param>
        /// <exception cref="ArgumentNullException"><paramref name="other"/> is <see langword="null"/>.</exception>
        public void Merge(Dictionary<EngagementComposition, List<AppliedEngagementModifier>> other)
        {
            if (other is null)
            {
                throw new ArgumentNullException(nameof(other));
            }

            foreach (var (key, appliedModifiers) in other)
            {
                if (!lookup.TryGetValue(key, out var current))
                {
                    current = [];
                    lookup[key] = current;
                }

                foreach (var modifier in appliedModifiers)
                {
                    var copy = new AppliedEngagementModifier(modifier.Modifier, modifier.Holder)
                    {
                        UsageAttempts = modifier.UsageAttempts,
                        AppliedCount = modifier.AppliedCount
                    };

                    var foundIndex = current.FindIndex(r => ReferenceEquals(r.Modifier, modifier.Modifier) && ReferenceEquals(r.Holder, modifier.Holder));

                    if (foundIndex >= 0)
                    {
                        current[foundIndex] = copy;
                    }
                    else
                    {
                        current.Add(copy);
                    }
                }
            }
        }
    }
}
