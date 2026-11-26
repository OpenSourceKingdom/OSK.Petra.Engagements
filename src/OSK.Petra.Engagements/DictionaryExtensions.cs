using OSK.Petra.Engagements.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace OSK.Petra.Engagements;

public static class DictionaryExtensions
{
    extension(Dictionary<object?, List<AppliedEngagementModifier>> lookup)
    {
        public void Merge(Dictionary<object?, List<AppliedEngagementModifier>> other)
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
