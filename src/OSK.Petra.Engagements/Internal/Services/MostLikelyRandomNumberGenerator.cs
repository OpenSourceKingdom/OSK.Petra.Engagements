using OSK.Petra.Probabilities.Models;
using OSK.Petra.Probabilities.Ports;
using System;

namespace OSK.Petra.Engagements.Internal.Services;

internal class MostLikelyRandomNumberGenerator : IRandomNumberGenerator
{
    #region IRandomNumberGenerator

    public IRandomNumberGenerator Clone()
        => new MostLikelyRandomNumberGenerator();

    public RandomNumberGeneratorState GetState()
    {
        throw new NotImplementedException();
    }

    public double NextDouble(double min, double max)
        => min == max
            ? min
            : (min + max) / 2;

    public int NextInteger(int min, int max)
        => min == max
            ? min
            : (min + max) / 2;

    #endregion
}
