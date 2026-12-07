using OSK.Petra.Engagements.Internal.Services;
using OSK.Petra.Probabilities;
using OSK.Petra.Probabilities.Ports;
using System;

namespace OSK.Petra.Engagements.Models;

/// <summary>
/// Supplies the randomness used for every roll in a scenario: damage, criticals, protection, counter strikes, and modifier chances.
/// </summary>
/// <remarks>
/// 💡Notes:
/// <list type="bullet">
/// <item>
/// When predicting, the scenario runs once per sample. Only a provider made with <see cref="FromFactory"/> can use a different generator for each sample.
/// The others reuse the same generator or roller for every sample.
/// </item>
/// </list>
/// </remarks>
public class ProbabilityProvider
{
    #region Static

    /// <summary>
    /// A deterministic provider that always rolls the midpoint of a range.
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>Useful for a single "expected" result.</item>
    /// <item>A chance roll compares against 0.5, so chances of at least 50% always succeed and lower chances always fail.</item>
    /// </list>
    /// </remarks>
    public readonly static ProbabilityProvider MostLikely = new(Probability.CreateRoller(new MostLikelyRandomNumberGenerator()));

    /// <summary>
    /// Creates a provider that uses <paramref name="generator"/> for every sample.
    /// </summary>
    /// <param name="generator">The generator to roll with.</param>
    /// <returns>The new provider.</returns>
    public static ProbabilityProvider FromGenerator(IRandomNumberGenerator generator)
        => new(_ => generator);

    /// <summary>
    /// Creates a provider that asks <paramref name="generatorFactory"/> for a new generator at the start of each sample.
    /// </summary>
    /// <param name="generatorFactory">Gets the generator for a sample, given the sample's zero-based index. Useful for seeding each sample differently but repeatably.</param>
    /// <returns>The new provider.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="generatorFactory"/> is <see langword="null"/>.</exception>
    public static ProbabilityProvider FromFactory(Func<long, IRandomNumberGenerator> generatorFactory)
        => new(generatorFactory);

    /// <summary>
    /// Creates a provider that uses <paramref name="roller"/> for every sample.
    /// </summary>
    /// <param name="roller">The roller to use.</param>
    /// <returns>The new provider.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="roller"/> is <see langword="null"/>.</exception>
    public static ProbabilityProvider FromRoller(IProbabilityRoller roller)
        => new(roller);

    #endregion

    #region Variables

    private readonly Func<long, IRandomNumberGenerator>? _factory;

    #endregion

    #region Constructors

    private ProbabilityProvider(IProbabilityRoller roller)
    {
        Roller = roller ?? throw new ArgumentNullException(nameof(roller));
    }

    private ProbabilityProvider(Func<long, IRandomNumberGenerator> factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));

        Roller = Probability.CreateRoller(factory(0));
    }

    #endregion

    #region Api

    internal IProbabilityRoller Roller { get; private set; }

    internal void UpdateGeneration(long generation)
    {
        Roller = _factory is null
            ? Roller
            : Probability.CreateRoller(_factory(generation));
    }

    #endregion
}
