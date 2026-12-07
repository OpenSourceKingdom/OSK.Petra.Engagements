using OSK.Petra.Engagements.Models;
using System.Collections.Generic;

namespace OSK.Petra.Engagements.Ports;

/// <summary>
/// A set of participants, scenario-wide modifiers, and the order their matchups run in.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>Usually built with an <see cref="IEngagementScenarioCreator"/> through the <see cref="EngagementSystemExtensions"/> overloads.</item>
/// </list>
/// </remarks>
public interface IEngagementScenario
{
    /// <summary>
    /// Every distinct participant in the scenario. Each one's composition is captured once when a run starts.
    /// </summary>
    IEnumerable<IEngagementParticipant> Participants { get; }

    /// <summary>
    /// Modifiers that apply across the whole scenario, rather than being held by a participant.
    /// </summary>
    IEnumerable<IEngagementModifier> GlobalModifiers { get; }

    /// <summary>
    /// Custom values for analyzers and modifiers.
    /// </summary>
    EngagementProperties ExtraProperties { get; }

    /// <summary>
    /// Creates a new enumerator over the scenario's matchups. Called once per sample.
    /// </summary>
    /// <returns>A new enumerator.</returns>
    IEngagementMatchupEnumerator CreateEnumerator();
}
