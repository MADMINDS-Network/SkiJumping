using System;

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
        public readonly MeasuredDistance Distance;

        internal JumpFrame(JumpPhase phase, double forward, double height, double speed, MeasuredDistance distance,
            double phaseSeconds, double skiClosure, double descentAngle)
        {
            Phase = phase;
            Forward = forward;
            Height = height;
            Speed = speed;
            Distance = distance;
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
        internal const int OutrunSeconds = 2;

        // Initial phone playtest value from GDD section 7.
        const double SkiClosureSeconds = 0.3;
        readonly double takeOffPower;
        JumpPhase phase;
        double start, speed, horizontal, vertical;
        double z = JumpHill.Gate;
        double height = JumpHill.RampHeight(JumpHill.Gate);
        int tick, phaseTick;
        MeasuredDistance measured;
        double closure;

        public JumpAttempt(double takeOffPower = 1)
        {
            this.takeOffPower = takeOffPower;
        }

        public JumpFrame Advance(double timestamp, bool tap = false)
        {
            // Bring the attempt to the input time first. A sparse replay must see the same phase
            // at a tap as a rendering client that sampled every frame.
            while (phase != JumpPhase.Gate && phase != JumpPhase.Results && tick + 1 <= (timestamp - start) * Hertz)
            {
                tick++;
                if (phase == JumpPhase.Inrun) Slide();
                else if (phase == JumpPhase.Flight) Fly();
                else RunOut();
            }

            if (phase == JumpPhase.Results && tap)
            {
                phase = JumpPhase.Gate;
                z = JumpHill.Gate;
                height = JumpHill.RampHeight(z);
                start = speed = horizontal = vertical = closure = 0;
                measured = default;
                tick = phaseTick = 0;
            }
            else if (phase == JumpPhase.Gate && tap)
            {
                start = timestamp;
                phase = JumpPhase.Inrun;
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

        double VelocityMagnitude => Math.Sqrt(horizontal * horizontal + vertical * vertical);

        void Fly()
        {
            double gap = height - JumpHill.SnowHeight(z);
            PrepareLanding(gap);
            horizontal -= (0.00052 * horizontal * horizontal + 1.2 * closure) * Step;
            vertical += (4.6 * (1 - 0.68 * closure) - Gravity) * Step;
            z += horizontal * Step;
            height += vertical * Step;
            speed = VelocityMagnitude;
            double remaining = height - JumpHill.SnowHeight(z);
            if (remaining > 0) return;

            // Interpolate between the final airborne sample and the first below the snow.
            z -= horizontal * Step * (-remaining / (gap - remaining));
            height = JumpHill.SnowHeight(z);
            measured = new MeasuredDistance(JumpHill.DistanceAt(z));
            phaseTick = tick;
            phase = JumpPhase.Landing;
        }

        void PrepareLanding(double gap)
        {
            if (z > 40 && gap <= 7)
                closure = Math.Min(1, closure + Step / SkiClosureSeconds);
        }

        void RunOut()
        {
            horizontal = Math.Max(0, horizontal - 5 * Step);
            z += horizontal * Step;
            double snow = JumpHill.SnowHeight(z);
            vertical = (snow - height) / Step;
            speed = VelocityMagnitude;
            height = snow;
            if (tick - phaseTick >= OutrunSeconds * Hertz)
            {
                phase = JumpPhase.Results;
                phaseTick = tick;
            }
        }
    }
}
