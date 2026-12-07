using OSK.Hexagonal.MetaData;
using OSK.Petra.Engagements.Models;

namespace OSK.Petra.Engagements.Ports;

/// <summary>
/// Resolves a single matchup into strikes.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>
/// The library provides <see cref="Analyzers.Standard.StandardMatchupAnalyzer"/>. To write your own, deriving from
/// <see cref="Analyzers.EngagementMatchupAnalyzerBase"/> gives you validation, modifiers, and counter strikes.
/// </item>
/// <item>Analyzers are created through the service provider, so constructor dependencies must be registered.</item>
/// </list>
/// </remarks>
[HexagonalIntegration(HexagonalIntegrationType.LibraryProvided, HexagonalIntegrationType.ConsumerOptional)]
public interface IEngagementMatchupAnalyzer
{
    /// <summary>
    /// Resolves the matchup described by <paramref name="context"/>.
    /// </summary>
    /// <param name="context">The matchup to assess.</param>
    /// <returns>The assessment of the matchup.</returns>
    MatchupAssessment AssessMatchup(IEngagementMatchupContext context);
}
