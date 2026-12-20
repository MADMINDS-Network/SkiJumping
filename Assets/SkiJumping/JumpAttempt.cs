using System;
using System.Globalization;

namespace SkiJumping
{
    public enum JumpPhase { Gate, Inrun, Flight, Landing, Results }

    public readonly struct JumpFrame
    {
        public readonly JumpPhase Phase;
        public readonly double Forward, Height, Speed;
        public readonly double PhaseSeconds, SkiClosure, DescentAngle;
        public bool FrontView => Phase == JumpPhase.Gate;
        public double Clearance => Height - (Phase < JumpPhase.Flight
            ? JumpHill.RampHeight(Forward) : JumpHill.SnowHeight(Forward));
        public readonly double Metres;
        public double DistancePoints => Metres <= JumpHill.K ? 0.5 * Metres : 60 + 1.8 * (Metres - JumpHill.K);
        public string PointsText => Math.Round(DistancePoints, 1, MidpointRounding.AwayFromZero)
            .ToString("F1", CultureInfo.InvariantCulture);

        internal JumpFrame(JumpPhase phase, double forward, double height, double speed, double metres,
            double phaseSeconds, double skiClosure, double descentAngle)
        {
            Phase = phase;
            Forward = forward;
            Height = height;
            Speed = speed;
            Metres = metres;
            PhaseSeconds = phaseSeconds;
            SkiClosure = skiClosure;
            DescentAngle = descentAngle;
        }
    }

    public sealed class JumpAttempt
    {
        const int Hertz = 120;
        const double Step = 1.0 / Hertz;
        const double Gravity = 9.81;
        readonly double takeOffPower;
        JumpPhase phase;
        double start, speed, horizontal, vertical;
        double z = JumpHill.Gate;
        double height = JumpHill.RampHeight(JumpHill.Gate);
        int tick, phaseTick;
        double measured, closure;

        public JumpAttempt(double takeOffPower = 1)
        {
            this.takeOffPower = takeOffPower;
        }

        public JumpFrame Advance(double timestamp, bool tap = false)
        {
            if (phase == JumpPhase.Results && tap)
            {
                phase = JumpPhase.Gate;
                z = JumpHill.Gate;
                height = JumpHill.RampHeight(z);
                start = speed = horizontal = vertical = measured = closure = 0;
                tick = phaseTick = 0;
            }
            else if (phase == JumpPhase.Gate && tap)
            {
                start = timestamp;
                phase = JumpPhase.Inrun;
            }

            // Count absolute ticks since the start tap so a slow render frame loses no simulation time.
            while (phase != JumpPhase.Gate && phase != JumpPhase.Results && tick + 1 <= (timestamp - start) * Hertz)
            {
                tick++;
                if (phase == JumpPhase.Inrun) Slide();
                else if (phase == JumpPhase.Flight) Fly();
                else RunOut();
            }
            double angle = phase < JumpPhase.Flight
                ? Math.Atan(JumpHill.RampGrade(z))
                : Math.Atan2(-vertical, horizontal);
            return new JumpFrame(phase, z, height, speed, measured, (tick - phaseTick) * Step,
                phase == JumpPhase.Flight ? closure : 1, angle);
        }

        void Slide()
        {
            double grade = JumpHill.RampGrade(z);
            double cosine = 1 / Math.Sqrt(1 + grade * grade);
            speed += (Gravity * grade * cosine - 0.28 - 0.0014 * speed * speed) * Step;
            z = Math.Min(0, z + speed * cosine * Step);
            height = JumpHill.RampHeight(z);
            if (z >= 0) TakeOff();
        }

        void TakeOff()
        {
            double grade = JumpHill.RampGrade(z);
            horizontal = speed / Math.Sqrt(1 + grade * grade);
            vertical = -horizontal * grade + 3.5 * takeOffPower;
            phase = JumpPhase.Flight;
            phaseTick = tick;
        }

        void Fly()
        {
            double gap = height - JumpHill.SnowHeight(z);
            PrepareLanding(gap);
            horizontal -= (0.00052 * horizontal * horizontal + 1.2 * closure) * Step;
            vertical += (4.6 * (1 - 0.68 * closure) - Gravity) * Step;
            z += horizontal * Step;
            height += vertical * Step;
            speed = Math.Sqrt(horizontal * horizontal + vertical * vertical);
            double remaining = height - JumpHill.SnowHeight(z);
            if (remaining > 0) return;

            // Interpolate between the final airborne sample and the first below the snow.
            z -= horizontal * Step * (-remaining / (gap - remaining));
            height = JumpHill.SnowHeight(z);
            measured = Math.Round(JumpHill.DistanceAt(z) * 2, MidpointRounding.AwayFromZero) / 2;
            phaseTick = tick;
            phase = JumpPhase.Landing;
        }

        void PrepareLanding(double gap)
        {
            if (z > 40 && gap <= 7)
                closure = Math.Min(1, closure + Step / 0.3);
        }

        void RunOut()
        {
            horizontal = Math.Max(0, horizontal - 5 * Step);
            z += horizontal * Step;
            double snow = JumpHill.SnowHeight(z);
            vertical = (snow - height) / Step;
            speed = Math.Sqrt(horizontal * horizontal + vertical * vertical);
            height = snow;
            if (tick - phaseTick >= 2 * Hertz)
            {
                phase = JumpPhase.Results;
                phaseTick = tick;
            }
        }
    }
}
