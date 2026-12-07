using OSK.Petra.Engagements.Models;
using System;
using System.Collections.Generic;

namespace OSK.Petra.Engagements.Ports;

/// <summary>
/// Builds an <see cref="IEngagementScenario"/>. See <see cref="EngagementScenarioCreatorExtensions"/> for shorthand overloads.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>
/// Unless <see cref="WithEnumerator"/> chooses otherwise, the scenario uses a <see cref="Enumerators.Fixed.FixedEngagementEnumerator"/>,
/// which runs each matchup once, in the order it was added.
/// </item>
/// </list>
/// </remarks>
public interface IEngagementScenarioCreator
{
    /// <summary>
    /// Adds a matchup. Every participant in a matchup becomes part of the scenario.
    /// </summary>
    /// <param name="matchup">The matchup to add.</param>
    /// <returns>The same creator, for chaining.</returns>
    /// <exception cref="InvalidOperationException">The matchup is missing its initiator or target, such as a <see langword="default"/> <see cref="EngagementMatchup"/>.</exception>
    IEngagementScenarioCreator WithMatchup(EngagementMatchup matchup);

    /// <summary>
    /// Adds a modifier that applies across the whole scenario.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>
    /// Only <see cref="EngagementModifierScope.Global"/> and <see cref="EngagementModifierScope.Entity"/> modifiers are kept.
    /// Modifiers with any other scope are silently ignored, since they need a holder.
    /// </item>
    /// </list>
    /// </remarks>
    /// <param name="modifier">The modifier to add.</param>
    /// <returns>The same creator, for chaining.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="modifier"/> is <see langword="null"/>.</exception>
    IEngagementScenarioCreator WithGlobalModifier(IEngagementModifier modifier);

    /// <summary>
    /// Sets a custom value on the scenario's <see cref="IEngagementScenario.ExtraProperties"/>.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="property">The property to set.</param>
    /// <param name="value">The value to store.</param>
    /// <returns>The same creator, for chaining.</returns>
    IEngagementScenarioCreator WithProperty<T>(EngagementProperty<T> property, T value);

    /// <summary>
    /// Chooses how the scenario's matchups are run, replacing the default fixed enumeration. Calling it again replaces the earlier choice.
    /// </summary>
    /// <param name="factory">Creates an enumerator over the added matchups. Called once per sample.</param>
    /// <returns>The same creator, for chaining.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="factory"/> is <see langword="null"/>.</exception>
    IEngagementScenarioCreator WithEnumerator(Func<IEnumerable<EngagementMatchup>, IEngagementMatchupEnumerator> factory);
}
