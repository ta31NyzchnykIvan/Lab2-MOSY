namespace lab1.Blocks
{
    public class PidBlock
    {
        private double kp, ki, kd;
        private double dt;

        private double integral = 0.0;
        private double prevMeasurement = 0.0;
        private double prevOutput = 0.0;

        private double outMin = 0.0;
        private double outMax = 100.0;

        public PidBlock(double step, double kp, double ki, double kd, double outMin = 0.0, double outMax = 100.0)
        {
            this.dt = step > 0 ? step : 0.1;
            this.kp = kp; this.ki = ki; this.kd = kd;
            this.outMin = outMin; this.outMax = outMax;
        }

        public void Reset(double measurement = 0.0, double output = 0.0)
        {
            integral = 0.0;
            prevMeasurement = measurement;
            prevOutput = output;
        }

        public void EnableAuto(double setpoint, double manualOutput, double measurement)
        {
            double derivative = (measurement - prevMeasurement) / dt;
            double error = setpoint - measurement;

            if (ki != 0)
            {
                integral = (manualOutput - kp * error + kd * derivative) / ki;
            }
            else
            {
                integral = 0.0;
            }

            prevMeasurement = measurement;
            prevOutput = manualOutput;
        }

        public double Update(double setpoint, double measurement)
        {
            double error = setpoint - measurement;

            double derivative = (measurement - prevMeasurement) / dt;

            integral += error * dt;

            double u = kp * error + ki * integral - kd * derivative;

            double uSat = u;
            if (uSat < outMin) uSat = outMin;
            if (uSat > outMax) uSat = outMax;

            if (ki != 0)
            {
                integral += (uSat - u) / ki;
            }

            prevMeasurement = measurement;
            prevOutput = uSat;
            return uSat;
        }
    }
}
