using NUnit.Framework;
using System.Collections.Generic;

namespace SkiJumping.Tests
{
    public sealed class JumpAttemptTests
    {
        [Test]
        public void StartTapChangesTheFrontViewAtTheGateToARearViewOfTheInrun()
        {
            var attempt = new JumpAttempt();

            var gate = attempt.Advance(15.0);
            Assert.That(gate.Phase, Is.EqualTo(JumpPhase.Gate));
            Assert.That(gate.FrontView, Is.True);

            var start = attempt.Advance(15.25, tap: true);
            Assert.That(start.Phase, Is.EqualTo(JumpPhase.Inrun));
            Assert.That(start.FrontView, Is.False);
        }

        [Test]
        public void TheSkierAcceleratesDownTheHillAndGlidesClearOfTheLipWithoutAnotherTap()
        {
            var attempt = new JumpAttempt();
            var start = attempt.Advance(0.2, tap: true);
            var early = attempt.Advance(1.2);
            var later = attempt.Advance(4.2);
            Assert.That(early.Forward, Is.GreaterThan(start.Forward));
            Assert.That(later.Height, Is.LessThan(early.Height));
            Assert.That(later.Speed, Is.GreaterThan(early.Speed));

            var flight = attempt.Advance(8.2);
            Assert.That(flight.Phase, Is.EqualTo(JumpPhase.Flight));
            Assert.That(flight.FrontView, Is.False);
            Assert.That(flight.Forward, Is.GreaterThan(0));
            Assert.That(flight.Clearance, Is.GreaterThan(1));
        }

        [Test]
        public void FirstSnowContactLocksTheMeasurementWhileTheSkierRunsOutToResults()
        {
            var attempt = new JumpAttempt();
            attempt.Advance(2, tap: true);
            var frame = attempt.Advance(10);
            Assert.That(frame.Phase, Is.EqualTo(JumpPhase.Flight));
            for (int i = 1; i < 360 && frame.Phase == JumpPhase.Flight; i++)
                frame = attempt.Advance(10 + i / 60.0);

            Assert.That(frame.Phase, Is.EqualTo(JumpPhase.Landing));
            Assert.That(frame.Clearance, Is.Zero.Within(0.001));
            Assert.That(frame.Metres, Is.EqualTo(140.0));
            var result = attempt.Advance(22);
            Assert.That(result.Phase, Is.EqualTo(JumpPhase.Results));
            Assert.That(result.Forward, Is.GreaterThan(frame.Forward));
            Assert.That(result.Metres, Is.EqualTo(frame.Metres));
            Assert.That(result.DistancePoints, Is.EqualTo(96.0));
        }

        [Test]
        public void RetryRestoresTheGateAndTheSameAttemptAtAnotherFrameRateEarnsTheSameResult()
        {
            var attempt = new JumpAttempt();
            var gate = attempt.Advance(0);
            attempt.Advance(0.17, tap: true);
            var first = attempt.Advance(16);
            Assert.That(first.Phase, Is.EqualTo(JumpPhase.Results));

            var retry = attempt.Advance(17.02, tap: true);
            Assert.That(retry.FrontView, Is.True);
            Assert.That(retry.Forward, Is.EqualTo(gate.Forward));
            Assert.That(retry.Metres, Is.Zero);
            Assert.That(retry.Speed, Is.Zero);
            Assert.That(attempt.Advance(28).Phase, Is.EqualTo(JumpPhase.Gate));

            attempt.Advance(29.125, tap: true);
            for (int i = 1; i < 450; i++)
                attempt.Advance(29.125 + i / 30.0);
            var again = attempt.Advance(45);
            Assert.That(again.Phase, Is.EqualTo(JumpPhase.Results));
            Assert.That(again.Metres, Is.EqualTo(first.Metres));
            Assert.That(again.DistancePoints, Is.EqualTo(first.DistancePoints));
        }

        [Test]
        public void DistancePointsChangeRateAtKAndContinueThroughH()
        {
            // Sweep launch power to land on both sides of each line using only complete attempts.
            var shown = new Dictionary<double, string>();
            for (int power = 400; power <= 1000; power += 2)
            {
                var attempt = new JumpAttempt(takeOffPower: power / 1000.0);
                attempt.Advance(0.125, tap: true);
                var result = attempt.Advance(20);
                Assert.That(result.Phase, Is.EqualTo(JumpPhase.Results));
                shown[result.Metres] = result.PointsText;
            }

            Assert.That(shown[118.5], Is.EqualTo("59.3"));
            Assert.That(shown[119.5], Is.EqualTo("59.8"));
            Assert.That(shown[120.0], Is.EqualTo("60.0"));
            Assert.That(shown[120.5], Is.EqualTo("60.9"));
            Assert.That(shown[135.0], Is.EqualTo("87.0"));
            Assert.That(shown[135.5], Is.EqualTo("87.9"));
        }

        [Test]
        public void AutomaticLandingClosesTheSkisInTheAirBeforeTouchdown()
        {
            var attempt = new JumpAttempt();
            attempt.Advance(1, tap: true);
            var flight = attempt.Advance(9);
            Assert.That(flight.SkiClosure, Is.Zero);

            bool closing = false, parallel = false;
            for (int i = 1; i <= 150; i++)
            {
                var frame = attempt.Advance(9 + i / 30.0);
                if (frame.Phase != JumpPhase.Flight) break;
                closing |= frame.SkiClosure > 0 && frame.SkiClosure < 1;
                parallel |= closing && frame.SkiClosure == 1 && frame.Clearance > 0;
            }
            Assert.That(parallel, Is.True);
        }
    }
}
