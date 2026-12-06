using OSK.Petra.Engagements.Internal;
using OSK.Petra.Probabilities;
using OSK.Petra.Probabilities.Ports;
using System;
using System.Security.Cryptography;

namespace OSK.Petra.Engagements.Models;

public class ProbabilityProvider
{
    #region Static

    public readonly static ProbabilityProvider MostLikely = new(Probability.CreateRoller(new MostLikelyRandomNumberGenerator()));

    public static ProbabilityProvider FromGenerator(IRandomNumberGenerator generator)
        => new(_ => generator);

    public static ProbabilityProvider FromFactory(Func<long, IRandomNumberGenerator> generatorFactory)
        => new(generatorFactory);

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
