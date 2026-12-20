using System;
using System.Globalization;

namespace SkiJumping
{
    // The scored distance is fixed at first contact, even as the skier travels down the outrun.
    public readonly struct MeasuredDistance
    {
        // GDD section 7 proposes rounding exact ties up for the first phone session.
        const MidpointRounding PlaytestTies = MidpointRounding.AwayFromZero;

        public readonly double Metres;
        public double Points => Metres <= JumpHill.K ? 0.5 * Metres : 60 + 1.8 * (Metres - JumpHill.K);

        internal MeasuredDistance(double surfaceMetres)
        {
            Metres = Math.Round(surfaceMetres * 2, PlaytestTies) / 2;
        }

        public string MetresText => Metres.ToString("F1", CultureInfo.InvariantCulture) + " m";
        public string PointsText => Math.Round(Points, 1, PlaytestTies).ToString("F1", CultureInfo.InvariantCulture);
    }
}
