using System;
using UnityEngine;

namespace BmcArcade.Core
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Vehicle Setup")]
        [SerializeField] private VehicleStats stats = new VehicleStats();
        [SerializeField] private bool useUnscaledInputSmoothing;

        [Header("Runtime (Read Only)")]
        [SerializeField] private float currentSpeed;
        [SerializeField] private float laneOffset;

        private readonly VehicleInputState inputState = new VehicleInputState();
        private Rigidbody cachedRigidbody;
        private float laneVelocity;
        private bool isCrashed;

        public float CurrentSpeed => currentSpeed;
        public bool IsBraking => inputState.BrakePressed;
        public bool IsGasPressed => inputState.GasPressed;
        public VehicleInputState InputState => inputState;

        public event Action<float> OnSpeedChanged;
        public event Action OnCrashed;
        public event Action<Collider> OnObstacleContact;

        private void Awake()
        {
            cachedRigidbody = GetComponent<Rigidbody>();
            cachedRigidbody.interpolation = RigidbodyInterpolation.Interpolate;
            cachedRigidbody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

            stats.ClampValues();
            currentSpeed = stats.minSpeed;
        }

        private void OnEnable()
        {
            ResetVehicleState();
        }

        private void FixedUpdate()
        {
            if (isCrashed)
            {
                return;
            }

            float deltaTime = Time.fixedDeltaTime;
            UpdateForwardSpeed(deltaTime);
            UpdateLaneOffset(deltaTime);
            MoveVehicle(deltaTime);
        }

        private void UpdateForwardSpeed(float deltaTime)
        {
            float targetSpeed = stats.minSpeed;

            if (inputState.GasPressed)
            {
                targetSpeed = stats.maxSpeed;
            }

            float speedRate = stats.accelerationRate;
            if (inputState.BrakePressed)
            {
                targetSpeed = stats.minSpeed;
                speedRate = stats.brakeDecelerationRate;
            }

            float previous = currentSpeed;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, speedRate * deltaTime);
            currentSpeed = Mathf.Clamp(currentSpeed, stats.minSpeed, stats.maxSpeed);

            if (!Mathf.Approximately(previous, currentSpeed))
            {
                OnSpeedChanged?.Invoke(currentSpeed);
            }
        }

        private void UpdateLaneOffset(float deltaTime)
        {
            float input = inputState.SteeringAxis;
            float targetOffset = input * stats.maxLaneOffset;
            float smoothTime = useUnscaledInputSmoothing ? stats.steeringSmoothing : stats.steeringSmoothing * (1f + (1f - Mathf.Clamp01(currentSpeed / stats.maxSpeed)));

            laneOffset = Mathf.SmoothDamp(laneOffset, targetOffset, ref laneVelocity, smoothTime, stats.laneChangeSpeed, deltaTime);
            laneOffset = Mathf.Clamp(laneOffset, -stats.maxLaneOffset, stats.maxLaneOffset);
        }

        private void MoveVehicle(float deltaTime)
        {
            Vector3 position = cachedRigidbody.position;
            Vector3 forwardMove = transform.forward * (currentSpeed * deltaTime);
            Vector3 lateralMove = transform.right * ((laneOffset - position.x) * stats.laneChangeSpeed * deltaTime);

            Vector3 targetPosition = position + forwardMove + lateralMove;
            targetPosition.x = laneOffset;
            cachedRigidbody.MovePosition(targetPosition);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (isCrashed)
            {
                return;
            }

            if (!collision.collider.CompareTag("Obstacle"))
            {
                return;
            }

            OnObstacleContact?.Invoke(collision.collider);

            Vector3 hitNormal = collision.contacts.Length > 0 ? collision.contacts[0].normal : Vector3.back;
            float headOnFactor = Vector3.Dot(hitNormal, transform.forward * -1f);
            float impactStrength = collision.relativeVelocity.magnitude;

            if (headOnFactor > 0.4f || impactStrength >= stats.hardImpactThreshold)
            {
                TriggerCrash();
            }
        }

        public void TriggerCrash()
        {
            if (isCrashed)
            {
                return;
            }

            isCrashed = true;
            inputState.ResetAll();
            OnCrashed?.Invoke();
        }

        public void ResetVehicleState()
        {
            isCrashed = false;
            inputState.ResetAll();
            currentSpeed = stats.minSpeed;
            laneOffset = transform.position.x;
            laneVelocity = 0f;
            OnSpeedChanged?.Invoke(currentSpeed);
        }

        public void SetGas(bool isPressed) => inputState.SetGas(isPressed);
        public void SetBrake(bool isPressed) => inputState.SetBrake(isPressed);
        public void SetSteerLeft(bool isPressed) => inputState.SetSteerLeft(isPressed);
        public void SetSteerRight(bool isPressed) => inputState.SetSteerRight(isPressed);
    }
}
