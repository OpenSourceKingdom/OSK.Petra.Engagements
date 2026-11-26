using System;
using System.Collections.Generic;
using System.Text;

namespace OSK.Petra.Engagements.Models;

public enum ModifierRollResult
{
    /// <summary>Wrong phase or condition not met. Nothing was counted.</summary>
    NotEligible,

    /// <summary>A usage cap was reached before rolling. No draw, no attempt.</summary>
    Exhausted,

    /// <summary>Rolled (or cached in this window) and failed.</summary>
    Failed,

    /// <summary>Newly succeeded on this call. Record it and apply it.</summary>
    Activated,

    /// <summary>Succeeded earlier and is still in force (cached window result or persisting effect).</summary>
    Active
}