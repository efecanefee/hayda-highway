namespace BmcArcade.Core
{
    public class VehicleInputState
    {
        public bool SteerLeft { get; private set; }
        public bool SteerRight { get; private set; }
        public bool GasPressed { get; private set; }
        public bool BrakePressed { get; private set; }

        public float SteeringAxis
        {
            get
            {
                if (SteerLeft == SteerRight)
                {
                    return 0f;
                }

                return SteerRight ? 1f : -1f;
            }
        }

        public void SetSteerLeft(bool isPressed) => SteerLeft = isPressed;
        public void SetSteerRight(bool isPressed) => SteerRight = isPressed;
        public void SetGas(bool isPressed) => GasPressed = isPressed;
        public void SetBrake(bool isPressed) => BrakePressed = isPressed;

        public void ResetAll()
        {
            SteerLeft = false;
            SteerRight = false;
            GasPressed = false;
            BrakePressed = false;
        }
    }
}
