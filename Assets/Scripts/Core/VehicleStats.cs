using UnityEngine;

namespace BmcArcade.Core
{
    [System.Serializable]
    public class VehicleStats
    {
        [Header("Speed")]
        [Min(1f)] public float minSpeed = 18f;
        [Min(1f)] public float maxSpeed = 52f;

        [Header("Acceleration/Brake")]
        [Min(0.1f)] public float accelerationRate = 8f;
        [Min(0.1f)] public float brakeDecelerationRate = 12f;

        [Header("Handling")]
        [Min(0.1f)] public float laneChangeSpeed = 4f;
        [Min(0.01f)] public float steeringSmoothing = 0.12f;
        [Min(0f)] public float maxLaneOffset = 2.2f;

        [Header("Collision")]
        [Tooltip("Crash is triggered if impact strength is over this threshold.")]
        [Min(0.1f)] public float hardImpactThreshold = 8f;

        public void ClampValues()
        {
            minSpeed = Mathf.Max(1f, minSpeed);
            maxSpeed = Mathf.Max(minSpeed, maxSpeed);
            accelerationRate = Mathf.Max(0.1f, accelerationRate);
            brakeDecelerationRate = Mathf.Max(0.1f, brakeDecelerationRate);
            laneChangeSpeed = Mathf.Max(0.1f, laneChangeSpeed);
            steeringSmoothing = Mathf.Max(0.01f, steeringSmoothing);
            maxLaneOffset = Mathf.Max(0f, maxLaneOffset);
            hardImpactThreshold = Mathf.Max(0.1f, hardImpactThreshold);
        }
    }
}
