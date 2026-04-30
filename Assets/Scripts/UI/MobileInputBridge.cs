using BmcArcade.Core;
using UnityEngine;

namespace BmcArcade.UI
{
    public class MobileInputBridge : MonoBehaviour
    {
        [SerializeField] private PlayerController playerController;

        public void OnSteerLeftDown() => playerController.SetSteerLeft(true);
        public void OnSteerLeftUp() => playerController.SetSteerLeft(false);

        public void OnSteerRightDown() => playerController.SetSteerRight(true);
        public void OnSteerRightUp() => playerController.SetSteerRight(false);

        public void OnGasDown() => playerController.SetGas(true);
        public void OnGasUp() => playerController.SetGas(false);

        public void OnBrakeDown() => playerController.SetBrake(true);
        public void OnBrakeUp() => playerController.SetBrake(false);
    }
}
